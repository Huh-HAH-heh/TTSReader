# 4. UML-модели системы

Диаграммы представлены в PlantUML и могут быть визуализированы расширением PlantUML или сервером рендеринга.

## 4.1. Диаграмма компонентов
```plantuml
@startuml
skinparam componentStyle rectangle
[MainPage / Library UI] --> [MainPageViewModel]
[ReaderPage] --> [TextViewModel]
[MainPageViewModel] --> [LibraryImportService]
[MainPageViewModel] --> [BookRepository]
[LibraryImportService] --> [BookStorageService]
[LibraryImportService] --> [ImportService]
[ImportService] --> [Fb2Parser]
[ImportService] --> [BookRepository]
[TextViewModel] --> [Fb2BookTextParser]
[TextViewModel] --> [TTS service]
[TextViewModel] --> [BookRepository]
[BookRepository] --> [DatabaseService]
[DatabaseService] --> [SQLite]
[SettingsService] --> [MAUI Preferences]
[FolderPickerService] --> [OS Folder Picker]
[TTS service] --> [Android TextToSpeech]
[TTS service] --> [Windows SpeechSynthesizer / MediaPlayer]
@enduml
```

## 4.2. Диаграмма последовательности импорта
```plantuml
@startuml
actor Reader
participant MainPage
participant MainPageViewModel as VM
participant FolderPickerService as Picker
participant LibraryImportService as Import
participant BookStorageService as Storage
participant ImportService as Scanner
participant Fb2Parser as Parser
participant BookRepository as Repo
database SQLite
Reader -> MainPage: Выбрать папку
MainPage -> VM: AddDirectoryCommand
VM -> Picker: PickFolderAsync()
Picker --> VM: URI / путь
VM -> Import: ImportAsync()
Import -> Storage: Скопировать FB2
Storage --> Import: Завершение копирования
Import -> Scanner: ScanAsync()
loop каждый FB2
 Scanner -> Repo: Проверить существование
 Repo -> SQLite: SELECT
 SQLite --> Repo: Результат
 alt новая книга
  Scanner -> Parser: Разобрать metadata
  Parser --> Scanner: title, author, cover
  Scanner -> Repo: AddAsync(Book)
  Repo -> SQLite: INSERT
 else уже импортирована
  Scanner -> Scanner: Пропустить
 end
end
Import --> VM: Результат импорта
VM -> Repo: Получить видимые книги
Repo -> SQLite: SELECT
SQLite --> Repo: Список книг
VM --> MainPage: Обновить библиотеку
@enduml
```

## 4.3. Диаграмма последовательности чтения
```plantuml
@startuml
actor Reader
participant BookCard
participant ReaderPage
participant TextViewModel as VM
participant Fb2BookTextParser as Parser
participant TTS
participant BookRepository as Repo
database SQLite
Reader -> BookCard: Выбрать книгу
BookCard -> ReaderPage: Navigate(Book)
ReaderPage -> VM: Передать Book
VM -> TTS: Stop previous playback
VM -> Parser: Parse(FilePath)
Parser --> VM: BookDocument
VM -> VM: Нормализовать индексы
VM -> Repo: Сохранить прогресс
Repo -> SQLite: UPDATE
Reader -> ReaderPage: Play
ReaderPage -> VM: TogglePlaybackCommand
VM -> TTS: Start(paragraphs, index)
loop Абзацы
 TTS --> VM: ParagraphStarted
 VM -> Repo: Сохранить позицию
 TTS --> VM: ParagraphCompleted
end
Reader -> ReaderPage: Next / Previous
ReaderPage -> VM: MoveParagraph
VM -> TTS: Stop
VM -> Repo: Сохранить позицию
@enduml
```

## 4.4. Диаграмма классов предметной области
```plantuml
@startuml
class Book {
 +Guid Id
 +string Title
 +string Author
 +BookStatus Status
 +string FilePath
 +string? CoverPath
 +DateTime AddedAt
 +DateTime? LastOpenedAt
 +int LastChapterIndex
 +int LastParagraphIndex
 +bool TtsEnabled
}
enum BookStatus { Visible; Hidden; Broken; Missing }
class BookDocument { +List<Chapter> Chapters }
class Chapter { +string Title; +List<Paragraph> Paragraphs }
class Paragraph { +ParagraphType Type; +List<Sentence> Sentences }
class Sentence { +string Text }
enum ParagraphType { Paragraph; Subtitle; TextAuthor; Epigraph; Cite; Poem; Stanza }
BookDocument "1" *-- "0..*" Chapter
Chapter "1" *-- "0..*" Paragraph
Paragraph "1" *-- "0..*" Sentence
Book --> BookStatus
@enduml
```

## 4.5. Диаграмма состояний воспроизведения
```plantuml
@startuml
[*] --> Ready
Ready --> Speaking : Play
Speaking --> Paused : Pause
Paused --> Speaking : Resume
Speaking --> Ready : Stop
Paused --> Ready : Stop
Speaking --> Ready : End / Error
@enduml
```

## 4.6. Диаграмма деятельности открытия книги
```plantuml
@startuml
start
:Получить выбранную книгу;
:Остановить прежнее воспроизведение;
:Разобрать FB2;
if (Документ содержит главы?) then (да)
 :Ограничить индекс главы;
 if (Глава содержит абзацы?) then (да)
  :Ограничить индекс абзаца;
 else (нет)
  :Найти соседнюю непустую главу;
 endif
else (нет)
 :Сформировать пустое состояние;
endif
:Сохранить прогресс;
:Обновить экран чтения;
stop
@enduml
```

## 4.7. Примечания
Модели отражают логические взаимодействия и не являются исчерпывающей схемой всех классов. Реальная модель FB2 ограничена возможностями текущего парсера. Названия классов/сервисов необходимо сверять с исходниками при крупных рефакторингах.
