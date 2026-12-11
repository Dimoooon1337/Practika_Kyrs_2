using System;
using System.Collections.Generic;
using BookingSystem.Models;
using BookingSystem.Tests.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BookingSystem.Tests;

/// <summary>
/// Проверяет бронирование с изолированными зависимостями.
/// </summary>
[TestClass]
public sealed class BookingServiceTests
{
    /// <summary>
    /// Хранит общий порядок вызовов зависимостей.
    /// </summary>
    private List<string> _calls = null!;

    /// <summary>
    /// Имитирует мероприятие и доступные места.
    /// </summary>
    private FakeEventRepository _eventRepository = null!;

    /// <summary>
    /// Запоминает сохранённое бронирование.
    /// </summary>
    private FakeBookingRepository _bookingRepository = null!;

    /// <summary>
    /// Имитирует оплату.
    /// </summary>
    private FakePaymentService _paymentService = null!;

    /// <summary>
    /// Предоставляет фиксированное время.
    /// </summary>
    private FakeClock _clock = null!;

    /// <summary>
    /// Предоставляет фиксированный идентификатор.
    /// </summary>
    private FakeBookingIdGenerator _idGenerator = null!;

    /// <summary>
    /// Хранит проверяемый сервис.
    /// </summary>
    private BookingService _service = null!;

    /// <summary>
    /// Создаёт новые зависимости и сервис перед каждым тестом.
    /// </summary>
    [TestInitialize]
    public void Initialize()
    {
        _calls = new List<string>();
        _eventRepository = new FakeEventRepository(_calls);
        _bookingRepository = new FakeBookingRepository(_calls);
        _paymentService = new FakePaymentService(_calls);
        _clock = new FakeClock(_calls)
        {
            FixedUtcNow = new DateTimeOffset(
                2026, 11, 29, 12, 0, 0, TimeSpan.Zero)
        };
        _idGenerator = new FakeBookingIdGenerator(_calls)
        {
            BookingId = new Guid(
                "153e03f4-d843-4ca6-bf86-a705a7638bf9")
        };
        _service = new BookingService(
            _eventRepository,
            _bookingRepository,
            _paymentService,
            _clock,
            _idGenerator);
    }

    /// <summary>
    /// Проверяет результат и взаимодействия успешной операции.
    /// </summary>
    [TestMethod]
    public void CreateBooking_Success_ReturnsConfirmedBooking()
    {
        // Arrange.
        BookingRequest request = CreateValidRequest();
        int initialSeats = _eventRepository.AvailableSeats;
        var expectedCalls = new[]
        {
            "Exists",
            "GetAvailableSeats",
            "CreateId",
            "UtcNow",
            "ReserveSeats",
            "Charge",
            "Save"
        };

        // Act.
        Booking booking = _service.CreateBooking(request);

        // Assert.
        Assert.AreEqual(_idGenerator.BookingId, booking.Id);
        Assert.AreEqual(_clock.FixedUtcNow, booking.CreatedAt);
        Assert.AreEqual(request.EventId, booking.EventId);
        Assert.AreEqual(
            request.CustomerEmail,
            booking.CustomerEmail);
        Assert.AreEqual(request.SeatsCount, booking.SeatsCount);
        Assert.AreEqual(1000m, booking.TotalAmount);
        Assert.AreEqual(
            BookingStatus.Confirmed,
            booking.Status);
        Assert.AreEqual(1, _eventRepository.ExistsCallCount);
        Assert.AreEqual(
            1,
            _eventRepository.AvailableSeatsCallCount);
        Assert.AreEqual(
            request.EventId,
            _eventRepository.CheckedEventId);
        Assert.AreEqual(
            request.EventId,
            _eventRepository.AvailabilityEventId);
        Assert.AreEqual(1, _eventRepository.ReserveCallCount);
        Assert.AreEqual(0, _eventRepository.ReleaseCallCount);
        Assert.AreEqual(
            request.EventId,
            _eventRepository.ReservedEventId);
        Assert.AreEqual(
            request.SeatsCount,
            _eventRepository.ReservedSeatsCount);
        Assert.AreEqual(
            initialSeats - request.SeatsCount,
            _eventRepository.AvailableSeats);
        Assert.AreEqual(1, _paymentService.ChargeCallCount);
        Assert.AreEqual(
            request.CustomerEmail,
            _paymentService.LastCustomerEmail);
        Assert.AreEqual(1000m, _paymentService.LastAmount);
        Assert.AreEqual(1, _idGenerator.CreateCallCount);
        Assert.AreEqual(1, _clock.ReadCallCount);
        Assert.AreEqual(1, _bookingRepository.SaveCallCount);
        Assert.AreSame(booking, _bookingRepository.SavedBooking);
        CollectionAssert.AreEqual(expectedCalls, _calls);
    }

    /// <summary>
    /// Проверяет освобождение мест при отклонённой оплате.
    /// </summary>
    [TestMethod]
    public void CreateBooking_PaymentFails_ReleasesSeats()
    {
        // Arrange.
        BookingRequest request = CreateValidRequest();
        int initialSeats = _eventRepository.AvailableSeats;
        _paymentService.ShouldSucceed = false;
        var expectedCalls = new[]
        {
            "Exists",
            "GetAvailableSeats",
            "CreateId",
            "UtcNow",
            "ReserveSeats",
            "Charge",
            "ReleaseSeats",
            "Save"
        };

        // Act.
        Booking booking = _service.CreateBooking(request);

        // Assert.
        Assert.AreEqual(
            BookingStatus.PaymentFailed,
            booking.Status);
        Assert.AreEqual(_idGenerator.BookingId, booking.Id);
        Assert.AreEqual(_clock.FixedUtcNow, booking.CreatedAt);
        Assert.AreEqual(1000m, booking.TotalAmount);
        Assert.AreEqual(1, _eventRepository.ReserveCallCount);
        AssertReleasedSeats(request, initialSeats);
        Assert.AreEqual(1, _paymentService.ChargeCallCount);
        Assert.AreEqual(1000m, _paymentService.LastAmount);
        Assert.AreEqual(1, _bookingRepository.SaveCallCount);
        Assert.AreSame(booking, _bookingRepository.SavedBooking);
        CollectionAssert.AreEqual(expectedCalls, _calls);
    }

    /// <summary>
    /// Проверяет откат и повторный выброс исходного исключения.
    /// </summary>
    [TestMethod]
    public void CreateBooking_PaymentThrows_RethrowsException()
    {
        // Arrange.
        BookingRequest request = CreateValidRequest();
        int initialSeats = _eventRepository.AvailableSeats;
        var expectedException = new InvalidOperationException(
            "Платёжный сервис недоступен.");
        _paymentService.ExceptionToThrow = expectedException;
        var expectedCalls = new[]
        {
            "Exists",
            "GetAvailableSeats",
            "CreateId",
            "UtcNow",
            "ReserveSeats",
            "Charge",
            "ReleaseSeats"
        };

        // Act.
        Action action = () => _service.CreateBooking(request);

        // Assert.
        InvalidOperationException actualException =
            Assert.ThrowsException<InvalidOperationException>(
                action);

        Assert.AreSame(expectedException, actualException);
        StringAssert.Contains(
            actualException.StackTrace ?? string.Empty,
            nameof(FakePaymentService.Charge));
        Assert.AreEqual(1, _eventRepository.ReserveCallCount);
        AssertReleasedSeats(request, initialSeats);
        Assert.AreEqual(1, _paymentService.ChargeCallCount);
        Assert.AreEqual(0, _bookingRepository.SaveCallCount);
        Assert.IsNull(_bookingRepository.SavedBooking);
        CollectionAssert.AreEqual(expectedCalls, _calls);
    }

    /// <summary>
    /// Проверяет недопустимое количество мест без зависимостей.
    /// </summary>
    /// <param name="seatsCount">Количество мест.</param>
    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(11)]
    [DataRow(100)]
    public void CreateBooking_InvalidSeats_ThrowsOutOfRange(
        int seatsCount)
    {
        // Arrange.
        BookingRequest request = CreateValidRequest() with
        {
            SeatsCount = seatsCount
        };

        // Act.
        Action action = () => _service.CreateBooking(request);

        // Assert.
        ArgumentOutOfRangeException exception =
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                action);

        Assert.AreEqual("SeatsCount", exception.ParamName);
        AssertNoDependencyCalls();
    }

    /// <summary>
    /// Проверяет отсутствие мероприятия без изменения данных.
    /// </summary>
    [TestMethod]
    public void CreateBooking_MissingEvent_Throws()
    {
        // Arrange.
        BookingRequest request = CreateValidRequest();
        _eventRepository.EventExists = false;
        var expectedCalls = new[]
        {
            "Exists"
        };

        // Act.
        Action action = () => _service.CreateBooking(request);

        // Assert.
        Assert.ThrowsException<InvalidOperationException>(
            action);
        Assert.AreEqual(1, _eventRepository.ExistsCallCount);
        Assert.AreEqual(
            0,
            _eventRepository.AvailableSeatsCallCount);
        AssertNoSideEffects();
        CollectionAssert.AreEqual(expectedCalls, _calls);
    }

    /// <summary>
    /// Проверяет нехватку мест без резервирования и оплаты.
    /// </summary>
    [TestMethod]
    public void CreateBooking_NotEnoughSeats_Throws()
    {
        // Arrange.
        BookingRequest request = CreateValidRequest();
        _eventRepository.AvailableSeats = request.SeatsCount - 1;
        var expectedCalls = new[]
        {
            "Exists",
            "GetAvailableSeats"
        };

        // Act.
        Action action = () => _service.CreateBooking(request);

        // Assert.
        Assert.ThrowsException<InvalidOperationException>(
            action);
        Assert.AreEqual(1, _eventRepository.ExistsCallCount);
        Assert.AreEqual(
            1,
            _eventRepository.AvailableSeatsCallCount);
        AssertNoSideEffects();
        Assert.AreEqual(
            request.SeatsCount - 1,
            _eventRepository.AvailableSeats);
        CollectionAssert.AreEqual(expectedCalls, _calls);
    }

    /// <summary>
    /// Проверяет расчёт стоимости для разных входных данных.
    /// </summary>
    /// <param name="seatsCount">Количество мест.</param>
    /// <param name="pricePerSeat">Цена одного места.</param>
    /// <param name="expectedTotal">Ожидаемая сумма.</param>
    [DataTestMethod]
    [DataRow(1, 100, 100)]
    [DataRow(2, 500, 1000)]
    [DataRow(3, 1250, 3750)]
    public void CreateBooking_Prices_CalculatesTotal(
        int seatsCount,
        int pricePerSeat,
        int expectedTotal)
    {
        // Arrange.
        BookingRequest request = CreateValidRequest() with
        {
            SeatsCount = seatsCount,
            PricePerSeat = pricePerSeat
        };

        // Act.
        Booking booking = _service.CreateBooking(request);

        // Assert.
        Assert.AreEqual(
            (decimal)expectedTotal,
            booking.TotalAmount);
        Assert.AreEqual(
            (decimal)expectedTotal,
            _paymentService.LastAmount);
    }

    /// <summary>
    /// Создаёт корректный запрос для отдельного теста.
    /// </summary>
    /// <returns>Новый запрос с корректными данными.</returns>
    private static BookingRequest CreateValidRequest()
    {
        return new BookingRequest(
            42,
            "customer@example.com",
            2,
            500m);
    }

    /// <summary>
    /// Проверяет параметры освобождения и восстановление мест.
    /// </summary>
    /// <param name="request">Исходный запрос.</param>
    /// <param name="initialSeats">Исходное число мест.</param>
    private void AssertReleasedSeats(
        BookingRequest request,
        int initialSeats)
    {
        Assert.AreEqual(1, _eventRepository.ReleaseCallCount);
        Assert.AreEqual(
            request.EventId,
            _eventRepository.ReleasedEventId);
        Assert.AreEqual(
            request.SeatsCount,
            _eventRepository.ReleasedSeatsCount);
        Assert.AreEqual(
            initialSeats,
            _eventRepository.AvailableSeats);
    }

    /// <summary>
    /// Проверяет отсутствие изменений и получения метаданных.
    /// </summary>
    private void AssertNoSideEffects()
    {
        Assert.AreEqual(0, _eventRepository.ReserveCallCount);
        Assert.AreEqual(0, _eventRepository.ReleaseCallCount);
        Assert.AreEqual(0, _paymentService.ChargeCallCount);
        Assert.AreEqual(0, _bookingRepository.SaveCallCount);
        Assert.IsNull(_bookingRepository.SavedBooking);
        Assert.AreEqual(0, _clock.ReadCallCount);
        Assert.AreEqual(0, _idGenerator.CreateCallCount);
    }

    /// <summary>
    /// Проверяет отсутствие любых вызовов зависимостей.
    /// </summary>
    private void AssertNoDependencyCalls()
    {
        AssertNoSideEffects();
        Assert.AreEqual(0, _eventRepository.ExistsCallCount);
        Assert.AreEqual(
            0,
            _eventRepository.AvailableSeatsCallCount);
        Assert.AreEqual(0, _calls.Count);
    }
}
