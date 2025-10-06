# Интеграция языковых ключей с INI моделями

## Обзор

Система интеграции языковых ключей позволяет привязать значения из файла `Language.txt` к существующим INI моделям через аннотации `LanguageKeyAttribute`. Это обеспечивает автоматическую локализацию UI элементов на основе метаданных модели.

## Компоненты системы

### 1. LanguageKeyAttribute

Атрибут для привязки свойств и классов к ключам из `Language.txt`:

```csharp
[LanguageKey("CustomUIDrawText", UICategory = "Checkbox", Description = "Enable UI modifications")]
public bool EnableUIModification { get; set; }
```

### 2. LanguageResolver

Сервис для получения языковых строк по ключам из аннотаций:

```csharp
var languageResolver = new LanguageResolver(localizationService);
string text = languageResolver.GetTextForProperty(property, "RU");
```

### 3. Обновленные INI модели

Все основные INI модели теперь содержат языковые аннотации:

- `Interface` - интерфейс и UI элементы
- `Graphics` - графические настройки  
- `BuffUi` - настройки баффов
- `Functions` - основные функции
- `CustomHealthManaText` - настройки текста здоровья/маны

## Использование

### Получение языковой строки для свойства

```csharp
var localizationService = new LocalizationService();
localizationService.LoadTranslations("Language.txt");

var languageResolver = new LanguageResolver(localizationService);

// Получаем свойство
var property = typeof(Interface).GetProperty(nameof(Interface.EnableUIModification));

// Получаем локализованное название
string russianText = languageResolver.GetTextForProperty(property, "RU");
string englishText = languageResolver.GetTextForProperty(property, "EN");

Console.WriteLine($"RU: {russianText}"); // "Включить Модификации UI"
Console.WriteLine($"EN: {englishText}"); // "Enable UI Modification"
```

### Получение языковой строки для класса

```csharp
var interfaceModel = new Interface();

// Получаем название секции
string sectionTitle = languageResolver.GetTextForClass(typeof(Interface), "RU");
Console.WriteLine(sectionTitle); // "Интерфейс"
```

### Получение всех языковых строк для объекта

```csharp
var graphicsModel = new Graphics();
var allTexts = languageResolver.GetAllPropertyTexts(graphicsModel, "RU");

foreach (var kvp in allTexts)
{
    var property = kvp.Key;
    var localizedText = kvp.Value;
    Console.WriteLine($"{property.Name}: {localizedText}");
}
```

### Работа с метаданными языковых ключей

```csharp
var buffUiModel = new BuffUi();
var metadata = languageResolver.GetLanguageKeyMetadata(buffUiModel);

Console.WriteLine($"Класс: {metadata.ObjectName}");
Console.WriteLine($"Ключ класса: {metadata.ClassLanguageKey}");
Console.WriteLine($"Свойств с ключами: {metadata.PropertyLanguageKeys.Count}");

foreach (var kvp in metadata.PropertyLanguageKeys)
{
    var property = kvp.Key;
    var langInfo = kvp.Value;
    
    Console.WriteLine($"Свойство: {property.Name}");
    Console.WriteLine($"Ключ: {langInfo.Key}");
    Console.WriteLine($"UI категория: {langInfo.UICategory}");
}
```

## Структура языковых аннотаций

### Аннотации классов

Каждая основная INI модель имеет аннотацию класса:

```csharp
[LanguageKey("InterfaceMenuText", Description = "Interface settings section")]
public sealed class Interface { ... }

[LanguageKey("DisplaySettings", Description = "Graphics and display settings section")]
public sealed class Graphics { ... }

[LanguageKey("BuffUI", Description = "Buff UI settings section")]
public sealed class BuffUi { ... }
```

### Аннотации свойств

Каждое свойство с UI представлением имеет языковую аннотацию:

```csharp
[Ini("INTERFACE", "ISCUSTOMUIDRAW")]
[LanguageKey("CustomUIDrawText", UICategory = "Checkbox")]
public bool EnableUIModification { get; set; }

[Ini("GRAPHICS", "FPSLIMIT")]
[LanguageKey("FPSLimit", UICategory = "NumericInput")]
public int FpsLimit { get; set; }

[Ini("BUFFUI", "REFRESHTIME")]
[LanguageKey("RefreshTime", UICategory = "NumericInput")]
public int RefreshTimeMs { get; set; }
```

## UI категории

Система поддерживает различные категории UI элементов:

- **Checkbox** - флажки (bool свойства)
- **NumericInput** - числовые поля (int, double свойства)
- **TextInput** - текстовые поля (string свойства)
- **Button** - кнопки
- **Label** - метки

## Создание динамического UI

Пример создания UI формы на основе языковых ключей:

```csharp
void CreateUISection<T>(T model, string language) where T : class
{
    var languageResolver = new LanguageResolver(localizationService);
    
    if (!languageResolver.HasLanguageAnnotations(model))
        return;
    
    var metadata = languageResolver.GetLanguageKeyMetadata(model);
    var sectionTitle = languageResolver.GetTextForClass(typeof(T), language);
    
    Console.WriteLine($"[{sectionTitle}]");
    
    foreach (var kvp in metadata.PropertyLanguageKeys)
    {
        var property = kvp.Key;
        var langInfo = kvp.Value;
        var localizedName = languageResolver.GetText(langInfo.Key, language);
        var value = property.GetValue(model);
        var uiCategory = langInfo.UICategory;
        
        // Создаем соответствующий UI элемент
        string uiElement = uiCategory switch
        {
            "Checkbox" => $"☐ {localizedName}",
            "NumericInput" => $"{localizedName}: [{value}]",
            "TextInput" => $"{localizedName}: \"{value}\"",
            _ => $"{localizedName}: {value}"
        };
        
        Console.WriteLine($"  {uiElement}");
    }
}

// Использование
var interfaceModel = new Interface { EnableUIModification = true };
CreateUISection(interfaceModel, "RU");
```

## Валидация языковых ключей

Система предоставляет инструменты для валидации:

```csharp
// Проверка наличия языковых аннотаций
bool hasAnnotations = languageResolver.HasLanguageAnnotations(model);

// Проверка наличия переводов
bool hasTranslation = localizationService.HasTranslation("CustomUIDrawText", "RU");

// Поиск отсутствующих переводов
var metadata = languageResolver.GetLanguageKeyMetadata(model);
foreach (var kvp in metadata.PropertyLanguageKeys)
{
    var key = kvp.Value.Key;
    if (!localizationService.HasTranslation(key, "RU"))
    {
        Console.WriteLine($"Отсутствует перевод: {key}");
    }
}
```

## Соответствие ключей из Language.txt

### Interface модель
- `InterfaceMenuText` → название секции
- `CustomUIDrawText` → EnableUIModification
- `SlimCursor` → SlimCursor  
- `BlackBarsText` → BlackBars
- `SimpleConsoleText` → Console
- `AbilityBarText` → AbilityButtons
- `ItemBarText` → ItemButtons
- и т.д.

### Graphics модель
- `DisplaySettings` → название секции
- `FPSStatusLabel` → FpsUnlocker
- `FPSLimit` → FpsLimit
- `FPSActiveInLobbyL` → ActiveInLobby
- `AutoUpdateL` → AutoUpdate
- и т.д.

### BuffUi модель
- `BuffUI` → название секции
- `Enable` → Enable
- `IsUpgradedBuffBarText` → UpgradedBuffBar
- `ShowIndicator` → ShowIndicator
- `RefreshTime` → RefreshTimeMs
- и т.д.

## Примеры использования

Полные примеры использования системы можно найти в файлах:
- `Examples/LanguageIntegrationExample.cs` - интеграция с существующими моделями
- `Examples/LanguageKeyUsageExample.cs` - использование функций получения строк по ключам

## Лучшие практики

1. **Всегда проверяйте наличие аннотаций** перед попыткой получения языковых строк
2. **Используйте UI категории** для правильного создания элементов интерфейса
3. **Валидируйте языковые ключи** при разработке новых функций
4. **Кэшируйте экземпляры** `LanguageResolver` для лучшей производительности
5. **Предоставляйте fallback значения** для отсутствующих переводов
