from pathlib import Path
from docx import Document
from docx.shared import Pt

ROOT = Path(__file__).resolve().parent


def read_text(path: Path) -> str:
    for encoding in ("utf-8", "utf-16", "cp1251"):
        try:
            return path.read_text(encoding=encoding)
        except UnicodeDecodeError:
            continue
    return path.read_text(errors="replace")


def setup(document: Document) -> None:
    style = document.styles["Normal"]
    style.font.name = "Times New Roman"
    style.font.size = Pt(12)


def add_table(document: Document, headers, rows) -> None:
    table = document.add_table(rows=1, cols=len(headers))
    table.style = "Table Grid"
    for index, header in enumerate(headers):
        table.rows[0].cells[index].text = str(header)
    for row in rows:
        cells = table.add_row().cells
        for index, value in enumerate(row):
            cells[index].text = str(value)


document = Document()
setup(document)

document.add_heading("Отчет по лабораторной работе №3", 0)
document.add_paragraph("Тема: Интеграционное тестирование.")
document.add_paragraph("Проект: регистрация пользователя.")
document.add_paragraph("Средства: C#, .NET 8, SQLite, xUnit.")

document.add_heading("Цель работы", level=1)
document.add_paragraph(
    "Создать проект, состоящий из нескольких взаимодействующих классов, и проверить их совместную "
    "работу интеграционными тестами с использованием тестовых заглушек для ввода пользователя и "
    "сторонней зависимости."
)

document.add_heading("Архитектура проекта", level=1)
add_table(document, ["Класс/интерфейс", "Назначение"], [
    ("RegistrationValidator", "Статический метод проверки данных регистрации из Lab1."),
    ("SqliteRegistrationDatabase", "Класс работы с SQLite-БД: Add, Get, Delete."),
    ("IUserInputProvider", "Интерфейс получения данных от пользователя."),
    ("ConsoleUserInputProvider", "Консольная реализация получения логина, пароля и подтверждения."),
    ("IResultSender", "Интерфейс отправки результата сторонней зависимости."),
    ("EmailServerClient", "Имитация отправки результата email-серверу."),
    ("RegistrationController", "Контроллер бизнес-логики: ввод, БД, вычисление результата, отправка."),
])

document.add_heading("Структура записи БД", level=1)
add_table(document, ["Поле", "Описание"], [
    ("login", "Логин пользователя."),
    ("password", "Пароль пользователя."),
    ("confirmation", "Подтверждение пароля."),
    ("authorization_result", "Результат проверки: True/False."),
    ("error_message", "Сообщение об ошибке, если проверка неуспешна."),
])
document.add_paragraph("Запись идентифицируется составным ключом: логин, пароль, подтверждение пароля.")

document.add_heading("Бизнес-логика контроллера", level=1)
document.add_paragraph(
    "Контроллер запрашивает данные через IUserInputProvider. Затем он ищет запись в БД. "
    "Если запись отсутствует, выполняется проверка через RegistrationValidator и результат сохраняется "
    "в БД. Если запись есть, результат берется из БД. После этого строка результата отправляется через "
    "IResultSender, а метод возвращает RegistrationResult."
)

document.add_heading("Реализованные тесты", level=1)
add_table(document, ["№", "Тест", "Тип", "Что проверяет", "Статус"], [
    (1, "Controller_WhenRecordIsAbsent_ValidatesAddsToDatabaseSendsAndReturnsResult", "Интеграционный", "Контроллер + валидатор + SQLite + отправка результата", "Пройден"),
    (2, "Controller_WhenRecordExists_UsesDatabaseValueAndDoesNotAddDuplicate", "Интеграционный", "Получение результата из БД без повторного вычисления", "Пройден"),
    (3, "Controller_WithInvalidInput_StoresFailedResultAndSendsError", "Интеграционный", "Сохранение ошибки в БД и отправка строки ошибки", "Пройден"),
    (4, "SqliteDatabase_AddGetDelete_PerformsCrudOperations", "Интеграционный", "CRUD-операции реальной SQLite-БД", "Пройден"),
    (5, "ConsoleInputProvider_ReadsThreeInputLines", "Дополнительный", "Получение трех строк пользовательского ввода", "Пройден"),
    (6, "EmailServerClient_StoresSentMessage", "Дополнительный", "Имитация передачи результата email-серверу", "Пройден"),
    (7, "EmailServerClient_RejectsEmptyMessage", "Дополнительный", "Обработка пустой строки результата", "Пройден"),
])

document.add_heading("Результаты тестирования", level=1)
document.add_paragraph("Всего реализовано 7 тестов. Пройдено: 7. Не пройдено: 0.")
document.add_paragraph(read_text(ROOT / "test-results.txt")[:3000])

document.add_heading("Вывод", level=1)
document.add_paragraph(
    "В ходе лабораторной работы создан проект с несколькими взаимодействующими модулями и контроллером. "
    "Интеграционные тесты подтвердили корректную совместную работу пользовательского ввода, бизнес-логики, "
    "валидации, SQLite-БД и имитации сторонней зависимости."
)

document.save(ROOT / "Lab3_IntegrationTesting_Report.docx")
