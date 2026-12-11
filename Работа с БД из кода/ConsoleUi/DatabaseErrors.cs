using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Practice.GameLibrary.ConsoleUi;

/// <summary>
/// Преобразует ошибки БД в понятные сообщения.
/// </summary>
public static class DatabaseErrors
{
    /// <summary>
    /// Выводит причину ошибки без строки подключения.
    /// </summary>
    /// <param name="exception">Ошибка доступа к БД.</param>
    public static void Print(Exception exception)
    {
        if (exception is DbUpdateConcurrencyException)
        {
            Console.WriteLine(
                "Запись изменена другим клиентом. "
                + "Повторите ввод.");

            return;
        }

        Exception cause = exception.GetBaseException();

        string message = cause is SqlException sql
            ? sql.Number switch
            {
                2601 or 2627 => "Такой ключ или имя уже заняты.",
                547 => "Нарушено ограничение БД. Проверьте ID, "
                    + "значения и зависимые записи.",
                4060 => "БД не найдена "
                    + "или доступ к ней запрещён.",
                18456 => "Сервер отклонил учётные данные.",
                _ => "Не удалось выполнить запрос. Проверьте "
                    + "сервер, подключение "
                    + "и установленную схему."
            }
            : "Не удалось сохранить данные. Проверьте "
                + "ограничения таблицы и доступ к БД.";

        Console.WriteLine(message);
    }
}
