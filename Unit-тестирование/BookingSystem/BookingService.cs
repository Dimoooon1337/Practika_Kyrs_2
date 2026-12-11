using System;
using BookingSystem.Abstractions;
using BookingSystem.Models;

namespace BookingSystem;

/// <summary>
/// Управляет созданием и оплатой бронирования.
/// </summary>
public sealed class BookingService
{
    /// <summary>
    /// Предоставляет мероприятие и управляет местами.
    /// </summary>
    private readonly IEventRepository _eventRepository;

    /// <summary>
    /// Сохраняет результаты бронирования.
    /// </summary>
    private readonly IBookingRepository _bookingRepository;

    /// <summary>
    /// Выполняет оплату.
    /// </summary>
    private readonly IPaymentService _paymentService;

    /// <summary>
    /// Предоставляет время создания бронирования.
    /// </summary>
    private readonly IClock _clock;

    /// <summary>
    /// Предоставляет идентификатор бронирования.
    /// </summary>
    private readonly IBookingIdGenerator _idGenerator;

    /// <summary>
    /// Создаёт сервис с заданными зависимостями.
    /// </summary>
    /// <param name="eventRepository">
    /// Хранилище мероприятий.
    /// </param>
    /// <param name="bookingRepository">
    /// Хранилище бронирований.
    /// </param>
    /// <param name="paymentService">Сервис оплаты.</param>
    /// <param name="clock">Источник времени.</param>
    /// <param name="idGenerator">
    /// Источник идентификаторов.
    /// </param>
    public BookingService(
        IEventRepository eventRepository,
        IBookingRepository bookingRepository,
        IPaymentService paymentService,
        IClock clock,
        IBookingIdGenerator idGenerator)
    {
        ArgumentNullException.ThrowIfNull(eventRepository);
        ArgumentNullException.ThrowIfNull(bookingRepository);
        ArgumentNullException.ThrowIfNull(paymentService);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(idGenerator);

        _eventRepository = eventRepository;
        _bookingRepository = bookingRepository;
        _paymentService = paymentService;
        _clock = clock;
        _idGenerator = idGenerator;
    }

    /// <summary>
    /// Проверяет запрос, резервирует места и проводит оплату.
    /// </summary>
    /// <param name="request">Данные для бронирования.</param>
    /// <returns>Сохранённый результат бронирования.</returns>
    /// <exception cref="ArgumentNullException">
    /// Запрос отсутствует.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Номер, количество мест или цена недопустимы.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Почта пуста или не содержит символ @.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Мероприятие отсутствует или мест недостаточно.
    /// </exception>
    public Booking CreateBooking(BookingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateRequest(request);
        EnsureAvailability(request);

        decimal totalAmount =
            request.SeatsCount * request.PricePerSeat;
        Guid bookingId = _idGenerator.Create();
        DateTimeOffset createdAt = _clock.UtcNow;

        _eventRepository.ReserveSeats(
            request.EventId,
            request.SeatsCount);

        bool paymentSucceeded;

        try
        {
            paymentSucceeded = _paymentService.Charge(
                request.CustomerEmail,
                totalAmount);
        }
        catch
        {
            _eventRepository.ReleaseSeats(
                request.EventId,
                request.SeatsCount);

            throw;
        }

        if (!paymentSucceeded)
        {
            _eventRepository.ReleaseSeats(
                request.EventId,
                request.SeatsCount);
        }

        BookingStatus status = paymentSucceeded
            ? BookingStatus.Confirmed
            : BookingStatus.PaymentFailed;

        var booking = new Booking(
            bookingId,
            request.EventId,
            request.CustomerEmail,
            request.SeatsCount,
            totalAmount,
            createdAt,
            status);

        _bookingRepository.Save(booking);

        return booking;
    }

    /// <summary>
    /// Проверяет данные до вызова внешних зависимостей.
    /// </summary>
    /// <param name="request">Данные для проверки.</param>
    private static void ValidateRequest(BookingRequest request)
    {
        if (request.EventId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.EventId),
                request.EventId,
                "Номер мероприятия должен быть больше нуля.");
        }

        if ((string.IsNullOrWhiteSpace(
                request.CustomerEmail)) ||
            (!request.CustomerEmail.Contains('@')))
        {
            throw new ArgumentException(
                "Почта не должна быть пустой и должна иметь @.",
                nameof(request.CustomerEmail));
        }

        if ((request.SeatsCount < 1) ||
            (request.SeatsCount > 10))
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.SeatsCount),
                request.SeatsCount,
                "Количество мест должно быть от 1 до 10.");
        }

        if (request.PricePerSeat <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.PricePerSeat),
                request.PricePerSeat,
                "Цена места должна быть больше нуля.");
        }
    }

    /// <summary>
    /// Проверяет мероприятие и количество свободных мест.
    /// </summary>
    /// <param name="request">Данные для бронирования.</param>
    private void EnsureAvailability(BookingRequest request)
    {
        if (!_eventRepository.Exists(request.EventId))
        {
            throw new InvalidOperationException(
                "Мероприятие не найдено.");
        }

        int availableSeats =
            _eventRepository.GetAvailableSeats(request.EventId);

        if (availableSeats < request.SeatsCount)
        {
            throw new InvalidOperationException(
                "Недостаточно свободных мест.");
        }
    }
}
