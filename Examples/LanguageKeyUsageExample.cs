using System;
using System.Reflection;
using IrinaBot.WfeService.Attributes;
using IrinaBot.WfeService.Models;
using IrinaBot.WfeService.Services;

namespace IrinaBot.WfeService.Examples
{
    /// <summary>
    /// Пример использования функции получения языковых строк по ключам из аннотаций
    /// </summary>
    public static class LanguageKeyUsageExample
    {
        /// <summary>
        /// Основная демонстрация работы с языковыми ключами из аннотаций
        /// </summary>
        public static void DemonstrateLanguageKeyUsage()
        {
            // Инициализация
            var localizationService = new LocalizationService();
            localizationService.LoadTranslations("Language.txt");
            
            var languageResolver = new LanguageResolver(localizationService);
            
            Console.WriteLine("=== Получение языковых строк по ключам из аннотаций ===\n");
            
            // Пример 1: Получение строки для конкретного свойства
            Console.WriteLine("--- Пример 1: Получение строки для свойства ---");
            
            var interfaceModel = new Interface();
            var enableUIProperty = typeof(Interface).GetProperty(nameof(Interface.EnableUIModification));
            
            if (enableUIProperty != null)
            {
                var russianText = languageResolver.GetTextForProperty(enableUIProperty, "RU");
                var englishText = languageResolver.GetTextForProperty(enableUIProperty, "EN");
                
                Console.WriteLine($"Свойство: {enableUIProperty.Name}");
                Console.WriteLine($"RU: {russianText}");
                Console.WriteLine($"EN: {englishText}");
                
                // Получаем ключ из аннотации
                var languageKeyAttr = enableUIProperty.GetCustomAttribute<LanguageKeyAttribute>();
                if (languageKeyAttr != null)
                {
                    Console.WriteLine($"Ключ из аннотации: {languageKeyAttr.Key}");
                    Console.WriteLine($"UI категория: {languageKeyAttr.UICategory}");
                }
            }
            
            // Пример 2: Получение строки для класса
            Console.WriteLine("\n--- Пример 2: Получение строки для класса ---");
            
            var classRussianText = languageResolver.GetTextForClass(typeof(Interface), "RU");
            var classEnglishText = languageResolver.GetTextForClass(typeof(Interface), "EN");
            
            Console.WriteLine($"Класс: {typeof(Interface).Name}");
            Console.WriteLine($"RU: {classRussianText}");
            Console.WriteLine($"EN: {classEnglishText}");
            
            // Пример 3: Автоматическое получение всех строк для объекта
            Console.WriteLine("\n--- Пример 3: Все свойства объекта ---");
            
            var graphicsModel = new Graphics
            {
                FpsUnlocker = true,
                FpsLimit = 144,
                ActiveInLobby = true
            };
            
            localizationService.CurrentLanguage = "RU";
            var allPropertyTexts = languageResolver.GetAllPropertyTexts(graphicsModel, "RU");
            
            Console.WriteLine($"Объект: {graphicsModel.GetType().Name}");
            foreach (var kvp in allPropertyTexts)
            {
                var property = kvp.Key;
                var localizedText = kvp.Value;
                var value = property.GetValue(graphicsModel);
                
                Console.WriteLine($"  {property.Name}: '{localizedText}' = {value}");
            }
            
            // Пример 4: Работа с метаданными
            Console.WriteLine("\n--- Пример 4: Метаданные языковых ключей ---");
            
            var buffUiModel = new BuffUi();
            var metadata = languageResolver.GetLanguageKeyMetadata(buffUiModel);
            
            Console.WriteLine($"Объект: {metadata.ObjectName}");
            Console.WriteLine($"Ключ класса: {metadata.ClassLanguageKey}");
            Console.WriteLine($"Описание класса: {metadata.ClassDescription}");
            Console.WriteLine($"Количество свойств с ключами: {metadata.PropertyLanguageKeys.Count}");
            
            foreach (var kvp in metadata.PropertyLanguageKeys)
            {
                var property = kvp.Key;
                var langInfo = kvp.Value;
                
                Console.WriteLine($"  Свойство: {property.Name}");
                Console.WriteLine($"    Ключ: {langInfo.Key}");
                Console.WriteLine($"    Описание: {langInfo.Description}");
                Console.WriteLine($"    UI категория: {langInfo.UICategory}");
                
                // Получаем переводы
                var ruText = languageResolver.GetText(langInfo.Key, "RU");
                var enText = languageResolver.GetText(langInfo.Key, "EN");
                Console.WriteLine($"    RU: {ruText}");
                Console.WriteLine($"    EN: {enText}");
            }
        }
        
        /// <summary>
        /// Демонстрация создания универсальной функции для получения UI строк
        /// </summary>
        public static void DemonstrateUniversalUIStringFunction()
        {
            var localizationService = new LocalizationService();
            localizationService.LoadTranslations("Language.txt");
            
            var languageResolver = new LanguageResolver(localizationService);
            
            Console.WriteLine("\n=== Универсальная функция для UI строк ===\n");
            
            // Создаем универсальную функцию
            string GetUIString<T>(T model, string propertyName, string language = "RU") where T : class
            {
                var property = typeof(T).GetProperty(propertyName);
                if (property == null)
                    return $"Property '{propertyName}' not found";
                
                return languageResolver.GetTextForProperty(property, language);
            }
            
            // Тестируем функцию
            var interfaceModel = new Interface();
            var graphicsModel = new Graphics();
            var functionsModel = new Functions();
            
            Console.WriteLine("--- Тестирование универсальной функции ---");
            Console.WriteLine($"Interface.EnableUIModification (RU): {GetUIString(interfaceModel, nameof(Interface.EnableUIModification), "RU")}");
            Console.WriteLine($"Interface.SlimCursor (EN): {GetUIString(interfaceModel, nameof(Interface.SlimCursor), "EN")}");
            Console.WriteLine($"Graphics.FpsUnlocker (RU): {GetUIString(graphicsModel, nameof(Graphics.FpsUnlocker), "RU")}");
            Console.WriteLine($"Functions.EnforceHotkeys (EN): {GetUIString(functionsModel, nameof(Functions.EnforceHotkeys), "EN")}");
        }
        
        /// <summary>
        /// Демонстрация создания конфигуратора UI на основе языковых ключей
        /// </summary>
        public static void DemonstrateUIConfigurator()
        {
            var localizationService = new LocalizationService();
            localizationService.LoadTranslations("Language.txt");
            
            var languageResolver = new LanguageResolver(localizationService);
            
            Console.WriteLine("\n=== UI Конфигуратор на основе языковых ключей ===\n");
            
            // Симуляция создания UI конфигуратора
            void CreateUISection<T>(T model, string language) where T : class
            {
                if (!languageResolver.HasLanguageAnnotations(model))
                {
                    Console.WriteLine($"Модель {typeof(T).Name} не имеет языковых аннотаций");
                    return;
                }
                
                var metadata = languageResolver.GetLanguageKeyMetadata(model);
                var sectionTitle = languageResolver.GetTextForClass(typeof(T), language);
                
                Console.WriteLine($"\n[{sectionTitle}]");
                Console.WriteLine(new string('=', sectionTitle.Length + 2));
                
                foreach (var kvp in metadata.PropertyLanguageKeys)
                {
                    var property = kvp.Key;
                    var langInfo = kvp.Value;
                    var localizedName = languageResolver.GetText(langInfo.Key, language);
                    var value = property.GetValue(model);
                    var uiCategory = langInfo.UICategory ?? "Unknown";
                    
                    // Симуляция создания UI элемента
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
            
            // Создаем UI для разных моделей
            var models = new object[]
            {
                new Interface { EnableUIModification = true, SlimCursor = false, BlackBars = true },
                new Graphics { FpsUnlocker = true, FpsLimit = 144, ActiveInLobby = true },
                new BuffUi { Enable = true, UpgradedBuffBar = true, RefreshTimeMs = 100 },
                new Functions { EnforceHotkeys = true, Widescreen = false, MouseLock = true }
            };
            
            foreach (var model in models)
            {
                CreateUISection(model, "RU");
            }
            
            Console.WriteLine("\n--- Та же конфигурация на английском ---");
            
            foreach (var model in models)
            {
                CreateUISection(model, "EN");
            }
        }
        
        /// <summary>
        /// Демонстрация валидации и отладки языковых ключей
        /// </summary>
        public static void DemonstrateLanguageKeyDebugging()
        {
            var localizationService = new LocalizationService();
            localizationService.LoadTranslations("Language.txt");
            
            var languageResolver = new LanguageResolver(localizationService);
            
            Console.WriteLine("\n=== Отладка и валидация языковых ключей ===\n");
            
            var models = new object[]
            {
                new Interface(),
                new Graphics(),
                new BuffUi(),
                new Functions(),
                new CustomHealthManaText()
            };
            
            foreach (var model in models)
            {
                if (!languageResolver.HasLanguageAnnotations(model))
                {
                    Console.WriteLine($"❌ {model.GetType().Name}: Нет языковых аннотаций");
                    continue;
                }
                
                var metadata = languageResolver.GetLanguageKeyMetadata(model);
                Console.WriteLine($"✅ {model.GetType().Name}:");
                
                // Проверяем ключ класса
                if (!string.IsNullOrEmpty(metadata.ClassLanguageKey))
                {
                    var hasRU = localizationService.HasTranslation(metadata.ClassLanguageKey, "RU");
                    var hasEN = localizationService.HasTranslation(metadata.ClassLanguageKey, "EN");
                    var status = hasRU && hasEN ? "✅" : "❌";
                    Console.WriteLine($"  {status} Класс: {metadata.ClassLanguageKey} (RU:{hasRU}, EN:{hasEN})");
                }
                
                // Проверяем свойства
                var validProperties = 0;
                foreach (var kvp in metadata.PropertyLanguageKeys)
                {
                    var property = kvp.Key;
                    var langInfo = kvp.Value;
                    
                    var hasRU = localizationService.HasTranslation(langInfo.Key, "RU");
                    var hasEN = localizationService.HasTranslation(langInfo.Key, "EN");
                    
                    if (hasRU && hasEN)
                    {
                        validProperties++;
                    }
                    else
                    {
                        Console.WriteLine($"    ❌ {property.Name}: {langInfo.Key} (RU:{hasRU}, EN:{hasEN})");
                    }
                }
                
                Console.WriteLine($"  Валидных свойств: {validProperties}/{metadata.PropertyLanguageKeys.Count}");
            }
        }
    }
}
