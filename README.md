# TTSReader

**TTSReader** — локальное приложение на C#/.NET MAUI для чтения электронных книг FB2 и озвучивания текста средствами операционной системы.

[![Publish preview](https://github.com/Huh-HAH-heh/TTSReader/actions/workflows/publish-preview.yml/badge.svg)](https://github.com/Huh-HAH-heh/TTSReader/actions/workflows/publish-preview.yml)
[![Latest release](https://img.shields.io/github/v/release/Huh-HAH-heh/TTSReader?include_prereleases)](https://github.com/Huh-HAH-heh/TTSReader/releases)

## Скачать

Откройте [GitHub Releases](https://github.com/Huh-HAH-heh/TTSReader/releases). В Assets доступны Android APK и Windows x64 ZIP.

### Android
Скачайте **TTSReader-0.1.0-android-preview.zip** из Assets релиза, распакуйте архив и откройте APK на телефоне. Отдельный APK также приложен в Assets. При необходимости разрешите установку из выбранного источника. APK — предварительная Debug-сборка с временной debug-подписью; для стабильных обновлений понадобится постоянный ключ подписи.

### Windows
Скачайте **TTSReader-0.1.0-win-x64.zip**, распакуйте архив целиком и запустите BookReader.exe. Это portable-сборка, а не установщик.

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

Обе платформы публикуются как Preview. Успешная сборка Android подтверждает компиляцию и упаковку APK, но не заменяет ручную проверку установки, импорта FB2 и TTS на реальном устройстве. iOS и Mac Catalyst не заявляются как проверенные платформы.

Парсер поддерживает ограниченный профиль FB2. Вложенные секции и некоторые элементы формата могут быть пропущены. EPUB/PDF, полнотекстовый поиск, закладки, заметки и облачная синхронизация не входят в текущий функциональный объём.

Проект пока нацелен на .NET 9, поддержка которого завершилась 10 ноября 2026 года. Переход на .NET 10 LTS и повторное тестирование остаются следующими техническими задачами.

## Документация

- [Техническое задание](docs/02-technical-specification.md)
- [Архитектура и модель данных](docs/05-architecture-and-data.md)
- [План проекта](docs/06-project-plan.md)
- [Программа и методика испытаний](docs/07-test-program.md)
- [Риски и прослеживаемость требований](docs/08-traceability-and-risks.md)
- [Инструкция и сведения о выпуске](docs/RELEASE.md)
