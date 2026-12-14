# TTSReader

**TTSReader** — локальное приложение на C#/.NET MAUI для чтения электронных книг FB2 и озвучивания текста средствами операционной системы.

[![Publish Windows preview](https://github.com/Huh-HAH-heh/TTSReader/actions/workflows/publish-preview.yml/badge.svg)](https://github.com/Huh-HAH-heh/TTSReader/actions/workflows/publish-preview.yml)
[![Latest release](https://img.shields.io/github/v/release/Huh-HAH-heh/TTSReader?include_prereleases)](https://github.com/Huh-HAH-heh/TTSReader/releases)

## Скачать

Откройте [GitHub Releases](https://github.com/Huh-HAH-heh/TTSReader/releases) и скачайте архив **TTSReader-0.1.0-win-x64.zip** из Assets.

1. Распакуйте архив целиком в отдельную папку.
2. Запустите BookReader.exe.
3. Выберите папку с книгами FB2 и выполните импорт.

Это переносимая сборка для Windows x64, а не установщик. Не запускайте приложение непосредственно из ZIP.

## Возможности

- Выбор папки с книгами и импорт FB2-файлов.
- Извлечение названия, автора и встроенной обложки.
- Локальная библиотека на SQLite.
- Разбор поддерживаемой структуры FB2 на главы и абзацы.
- Чтение с навигацией по абзацам.
- Системное озвучивание текста: запуск, пауза, продолжение и остановка.
- Регулировка скорости речи от 0,5× до 2,0×.
- Сохранение последней позиции чтения и скорости речи.

## Технологии

- C#
- .NET 9 / .NET MAUI / XAML
- MVVM и Dependency Injection
- SQLite
- System.Xml.Linq
- Android TextToSpeech и Windows SpeechSynthesizer

## Статус и ограничения

Текущий предварительный выпуск публикует только Windows x64. Android-ветвь присутствует в исходном коде, но её сборка и приёмочные испытания должны подтверждаться отдельно. iOS и Mac Catalyst не заявляются как проверенные платформы.

Парсер поддерживает ограниченный профиль FB2 и не является полной реализацией спецификации. Вложенные секции и некоторые элементы формата могут быть пропущены. EPUB/PDF, полнотекстовый поиск, закладки, заметки и облачная синхронизация не входят в текущий функциональный объём.

Проект пока нацелен на .NET 9, поддержка которого завершилась 10 ноября 2026 года. Релиз помечен как Preview; переход на .NET 10 LTS и повторное тестирование остаются следующими техническими задачами.

## Документация

- [Техническое задание](docs/02-technical-specification.md)
- [Архитектура и модель данных](docs/05-architecture-and-data.md)
- [План проекта](docs/06-project-plan.md)
- [Программа и методика испытаний](docs/07-test-program.md)
- [Риски и прослеживаемость требований](docs/08-traceability-and-risks.md)
- [Инструкция и сведения о выпуске](docs/RELEASE.md)

## Сборка Windows x64

Проект использует .NET 9.0.321 и соответствующий MAUI workload. Для выбора нужного SDK создайте в корне временный файл global.json:

    {"sdk":{"version":"9.0.321","rollForward":"latestPatch"}}

Затем выполните в PowerShell:

    dotnet workload install maui-windows --skip-manifest-update
    dotnet publish BookReader.csproj -f net9.0-windows10.0.19041.0 -c Release -p:TargetFrameworks=net9.0-windows10.0.19041.0 -p:CheckEolWorkloads=false -p:RuntimeIdentifierOverride=win10-x64 -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true -p:SelfContained=true

.NET 9 снят с поддержки. Указанная конфигурация нужна только для воспроизводимости текущего Preview и не заменяет миграцию на поддерживаемую LTS-версию.

Автоматическая сборка и публикация Preview выполняются workflow Publish Windows preview.
