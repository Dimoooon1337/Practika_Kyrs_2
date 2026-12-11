# HTTP

Запросы к Банку России и `dummy.restapiexample.com` по условию задания.
Дата курсов валют - 14.01.2025.

## Запросы

| Действие | Метод и адрес |
| --- | --- |
| Получить курсы валют | `GET https://www.cbr.ru/scripts/XML_daily.asp?date_req=14/01/2025` |
| Создать Ivan Petrov | `POST https://dummy.restapiexample.com/api/v1/create` |
| Создать Anna Sidorova | `POST https://dummy.restapiexample.com/api/v1/create` |
| Получить список пользователей | `GET https://dummy.restapiexample.com/api/v1/employees` |

В учебном API пользователи представлены ресурсом `employees`.
Оба POST-запроса отправляют JSON с полями `name`, `salary`, `age`.
Тела запросов сохранены в [коллекции Postman](postman/HTTP.postman_collection.json).
Коллекция импортируется через Import, запросы выполняются по порядку.

## Запуск C#

Требуется .NET SDK 10 или новее с поддержкой .NET 10.
Из папки `HTTP`:

```powershell
dotnet run --project HttpRequests.csproj -- all 14.01.2025
```

Программа получает курсы, отправляет два запроса создания и запрашивает
список пользователей. Каждый класс находится в отдельном файле.
Повторный запуск снова отправляет оба запроса создания.

## Результаты и скриншоты Postman

Запросы выполнены 11.12.2026.

- ЦБ вернул `200 OK`, XML с курсами 43 валют на 14.01.2025.
- Запросы к учебному API после перенаправления получили HTML-страницу
  `Account Suspended!`. Статус `200 OK` относится к странице хостинга,
  успешное создание пользователей и получение списка не подтверждены.
  Вторая часть задания требует повторного выполнения после
  восстановления сервиса.

Скриншоты показывают фактические запросы и ответы.

### GET курсов валют

![GET курсов валют в Postman](screenshots/01-cbr-get.png)

### POST создания Ivan Petrov

![POST создания Ivan Petrov в Postman](screenshots/02-create-ivan-api-unavailable.png)

### POST создания Anna Sidorova

![POST создания Anna Sidorova в Postman](screenshots/03-create-anna-api-unavailable.png)

### GET списка пользователей

![GET списка пользователей в Postman](screenshots/04-get-employees-api-unavailable.png)
