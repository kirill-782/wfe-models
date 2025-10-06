# Система локализации WFE Service

## Обзор

Система локализации WFE Service предоставляет мощные инструменты для работы с многоязычными строками интерфейса. Система поддерживает все языки из файла `Language.txt` и позволяет легко переключаться между ними.

## Поддерживаемые языки

- **EN** - English (по умолчанию)
- **RU** - Русский
- **SE** - Svenska (шведский)
- **DE** - Deutsch (немецкий)
- **VN** - Tiếng Việt (вьетнамский)
- **CN** - 中文 (китайский)
- **KR** - 한국어 (корейский)
- **ES** - Español (испанский)
- **PT** - Português (португальский)

## Компоненты системы

### 1. LocalizationAttribute
Атрибут для привязки свойств к ключам локализации:

```csharp
[Localization("Progress", Description = "Progress indicator", Category = "UI")]
public string ProgressLabel { get; set; } = "Progress";
```

### 2. LocalizationService
Основной сервис для работы с переводами:

```csharp
var localizationService = new LocalizationService();
localizationService.LoadTranslations("Language.txt");
localizationService.CurrentLanguage = "RU";

string text = localizationService.GetText("Progress"); // "Прогресс"
```

### 3. LocalizationStrings
Статический класс с предопределенными строками:

```csharp
var progressString = LocalizationStrings.General.Progress;
string russianText = progressString.Russian; // "Прогресс"
string englishText = progressString.English; // "Progress"
string currentText = progressString.GetText("RU"); // "Прогресс"
```

### 4. Локализованные модели
Расширенные версии существующих моделей с поддержкой локализации:

- `LocalizedInterface` - для настроек интерфейса
- `LocalizedGraphics` - для графических настроек  
- `LocalizedBuffUi` - для настроек баффов

## Использование

### Базовое использование

```csharp
// Создание и настройка сервиса
var localizationService = new LocalizationService();
localizationService.LoadTranslations("Language.txt");
localizationService.CurrentLanguage = "RU";

// Получение переводов
string progress = localizationService.GetText("Progress"); // "Прогресс"
string save = localizationService.GetText("Save", "EN"); // "Save"
```

### Автоматическая локализация объектов

```csharp
var interfaceConfig = new LocalizedInterface();

// Применение локализации через атрибуты
localizationService.LocalizeObject(interfaceConfig, "RU");

// Теперь все свойства с атрибутами LocalizationAttribute содержат русские переводы
Console.WriteLine(interfaceConfig.ConsoleLabel); // "Консоль"
```

### Работа со статическими строками

```csharp
// Использование предопределенных строк
var saveString = LocalizationStrings.General.Save;
Console.WriteLine($"Key: {saveString.Key}"); // "Save"
Console.WriteLine($"RU: {saveString.Russian}"); // "Сохранить"
Console.WriteLine($"EN: {saveString.English}"); // "Save"

// Получение текста для текущего языка
string currentText = saveString.GetText(localizationService.CurrentLanguage);
```

### Создание локализованных конфигураций

```csharp
// Создание полностью локализованной конфигурации
var wfeConfig = new WfePresetConfig();

// Замена стандартных моделей на локализованные
var localizedInterface = new LocalizedInterface
{
    EnableUIModification = true,
    SlimCursor = false,
    BlackBars = true
};

var localizedGraphics = new LocalizedGraphics
{
    FpsUnlocker = true,
    FpsLimit = 144,
    ActiveInLobby = true
};

// Применение локализации
localizationService.LocalizeObject(localizedInterface);
localizationService.LocalizeObject(localizedGraphics);
```

### Динамическое управление переводами

```csharp
// Проверка наличия перевода
bool hasTranslation = localizationService.HasTranslation("Progress", "RU");

// Добавление нового перевода
localizationService.SetTranslation("CustomKey", "RU", "Пользовательский текст");
localizationService.SetTranslation("CustomKey", "EN", "Custom text");

// Получение всех доступных ключей
var allKeys = localizationService.GetAllKeys();
```

## Структура файла Language.txt

Система ожидает XML файл следующей структуры:

```xml
<root>
    <Translation>
        <Locales>
            <Locale>EN</Locale>
            <Locale>RU</Locale>
            <!-- другие языки -->
        </Locales>
        
        <Progress>
            <EN>Progress</EN>
            <RU>Прогресс</RU>
            <!-- переводы на другие языки -->
        </Progress>
        
        <!-- другие ключи переводов -->
    </Translation>
</root>
```

## Создание новых локализованных моделей

Для создания новой локализованной модели:

1. Создайте класс, наследующий от базовой модели
2. Добавьте атрибут `[Localization]` к классу
3. Добавьте свойства для UI-строк с атрибутами `[Localization]`

```csharp
[Localization("MySection", Category = "UI")]
public sealed class LocalizedMyModel : MyModel
{
    [Localization("MyKey", Description = "My custom label")]
    public string MyLabel { get; set; } = "Default Text";
}
```

## Лучшие практики

1. **Используйте статические строки** из `LocalizationStrings` для часто используемых переводов
2. **Группируйте переводы** по категориям (UI, Messages, Settings)
3. **Предоставляйте описания** в атрибутах для лучшей документации
4. **Используйте fallback на английский** если перевод не найден
5. **Кэшируйте экземпляр** `LocalizationService` для лучшей производительности

## Примеры использования

Полные примеры использования системы локализации можно найти в файле `Examples/LocalizationExample.cs`.
