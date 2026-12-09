# 4. UML-модели

Диаграммы описывают логическую структуру текущей реализации. Код PlantUML можно визуализировать средствами PlantUML. Схемы являются проектными моделями, а не заменой исходного кода.

## 4.1. Диаграмма компонентов

```plantuml
@startuml
skinparam componentStyle rectangle
package "Presentation" {
  [MainPage.xaml] as MainUI
  [ReaderPage.xaml] as ReaderUI
}
package "ViewModels" {
  [MainPageViewModelTextContentPaje] as MainVM
  [TextViewModel] as ReaderVM
}
package "Application services" {
  [FolderPickerService] as Picker
  [LibraryImportService] as LibraryImport
  [BookStorageService] as Storage
  [ImportService] as Import
  [Fb2Parser] as MetadataParser
  [Fb2CoverExtractor] as Cover
  [Fb2BookTextParser] as TextParser
  [SettingsService] as Settings
}
package "Persistence" {
  [BookRepository] as Repo
  [DatabaseService] as DB
  database "SQLite" as SQLite
}
package "Platform" {
  [Android Folder Picker / SAF] as AndroidPicker
  [Windows FolderPicker] as WindowsPicker
  [Android TextToSpeech] as AndroidTTS
  [Windows SpeechSynthesizer + MediaPlayer] as WindowsTTS
}
MainUI --> MainVM
ReaderUI --> ReaderVM
MainVM --> Picker
MainVM --> LibraryImport
MainVM --> Repo
LibraryImport --> Storage
LibraryImport --> Import
Import --> MetadataParser
Import --> Cover
Import --> Repo
ReaderVM --> TextParser
ReaderVM --> Repo
ReaderVM --> Settings
ReaderVM --> AndroidTTS
ReaderVM --> WindowsTTS
Repo --> DB
DB --> SQLite
Picker --> AndroidPicker
Picker --> WindowsPicker
@enduml
```

## 4.2. Диаграмма последовательности импорта

```plantuml
@startuml
actor Reader
participant MainPage
participant MainPageViewModel as VM
participant FolderPickerService as Picker
participant LibraryImportService as LibraryImport
participant BookStorageService as Storage
participant ImportService as Scanner
participant Fb2Parser as Parser
participant Fb2CoverExtractor as Cover
participant BookRepository as Repo
database SQLite
Reader -> MainPage: AddDirectoryCommand
MainPage -> VM: AddDirectoryAsync
VM -> Picker: PickFolderAsync()
Picker --> VM: URI / path
VM -> SettingsService: Save LibraryUri
VM -> LibraryImport: ImportAsync()
LibraryImport -> Storage: Copy FB2 to app storage
Storage --> LibraryImport: Copy completed
LibraryImport -> Scanner: ScanAsync()
loop each FB2
 Scanner -> Repo: ExistsAsync(path)
 Repo -> SQLite: SELECT by FilePath
 alt new record
  Scanner -> Parser: ParseAsync(path)
  Parser --> Scanner: title / author
  Scanner -> Cover: ExtractAsync(path)
  Cover --> Scanner: cover path / null
  Scanner -> Repo: AddAsync(Book)
  Repo -> SQLite: INSERT OR REPLACE
 else existing record
  Scanner -> Scanner: Skip
 end
end
VM -> Repo: GetVisibleBooksAsync()
Repo -> SQLite: SELECT Visible ORDER BY Title
SQLite --> VM: books
VM --> MainPage: Refresh collection
@enduml
```

## 4.3. Диаграмма последовательности чтения и TTS

```plantuml
@startuml
actor Reader
participant ReaderPage
participant TextViewModel as VM
participant Fb2BookTextParser as Parser
participant "TTS service" as TTS
participant BookRepository as Repo
database SQLite
Reader -> ReaderPage: Select book
ReaderPage -> VM: Set Book
VM -> TTS: Stop previous playback
VM -> Parser: Parse(FilePath)
Parser --> VM: BookDocument
VM -> VM: Build paragraph list / clamp indexes
VM -> Repo: UpdateAsync(Book)
Repo -> SQLite: UPDATE
Reader -> ReaderPage: Play
ReaderPage -> VM: TogglePlaybackCommand
VM -> TTS: Start(paragraphs, currentIndex)
loop paragraph sequence
 TTS --> VM: ParagraphStarted(index)
 VM -> Repo: Save progress
 TTS --> VM: ParagraphCompleted(index)
end
Reader -> ReaderPage: Previous / Next
ReaderPage -> VM: MoveParagraphAsync(direction)
VM -> TTS: Stop
VM -> Repo: Save new position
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

## 4.5. Диаграмма состояний TTS

```plantuml
@startuml
[*] --> Ready
Ready --> Speaking : Start
Speaking --> Paused : Pause
Paused --> Speaking : Resume
Speaking --> Ready : Stop
Paused --> Ready : Stop
Speaking --> Ready : Finish / Error
@enduml
```

## 4.6. Диаграмма деятельности открытия книги

```plantuml
@startuml
start
:Получить выбранную Book;
:Остановить прежнее воспроизведение;
:Выполнить Parse(FilePath);
if (Документ содержит главы?) then (да)
  :Ограничить индекс главы;
  :Сформировать список непустых абзацев;
  if (Текущая глава пуста?) then (да)
    :Найти соседнюю непустую главу;
  else (нет)
    :Ограничить индекс абзаца;
  endif
else (нет)
  :Показать пустое состояние;
endif
:Поставить сохранение прогресса в очередь;
:Обновить свойства UI;
stop
@enduml
```

## 4.7. Ограничения моделей

1. Текущий парсер текста проходит только по секциям верхнего уровня body и обрабатывает ограниченный набор дочерних элементов; рекурсивная обработка вложенных section не подтверждена.
2. Модель прогресса хранит только индексы главы и абзаца.
3. Отдельный use case выбора главы не включён, поскольку экран чтения предоставляет навигацию по абзацам.
4. Диаграмма компонентов показывает логические зависимости; точные жизненные циклы DI и платформенные compile-time ветви следует проверять по исходникам.
