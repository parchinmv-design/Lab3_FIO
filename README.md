# Lab3_FIO

Лабораторная работа №3: интеграционное тестирование.

## Проект

Проект реализует сценарий регистрации пользователя из лабораторной работы №1 и объединяет несколько модулей через `RegistrationController`.

## Состав

- `Lab3_Registration/RegistrationValidator.cs` - метод проверки регистрационных данных.
- `Lab3_Registration/SqliteRegistrationDatabase.cs` - работа с SQLite-БД: добавление, получение, удаление записи.
- `Lab3_Registration/ConsoleUserInputProvider.cs` - получение данных пользователя через интерфейс `IUserInputProvider`.
- `Lab3_Registration/EmailServerClient.cs` - имитация отправки результата сторонней зависимости через интерфейс `IResultSender`.
- `Lab3_Registration/RegistrationController.cs` - бизнес-логика: ввод, проверка/чтение БД, запись в БД, отправка результата.
- `Lab3_Registration.Tests` - интеграционные и дополнительные тесты.
- `Lab3_IntegrationTesting_Report.docx` - отчет.
- `test-results.txt` - протокол запуска тестов.

## Запуск тестов

```powershell
dotnet test .\Lab3_FIO.sln
```

## Результат

Реализовано 7 тестов:

- 4 интеграционных теста с контроллером и SQLite/CRUD;
- 3 дополнительных теста для консольного ввода и имитации email-сервера.

Статистика: `7/7` тестов пройдено.
