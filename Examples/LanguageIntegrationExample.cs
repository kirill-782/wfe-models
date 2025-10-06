using System;
using System.Linq;
using IrinaBot.WfeService.Models;
using IrinaBot.WfeService.Services;

namespace IrinaBot.WfeService.Examples
{
    /// <summary>
    /// Пример интеграции языковых строк с существующими INI моделями
    /// </summary>
    public static class LanguageIntegrationExample
    {
        /// <summary>
        /// Демонстрация работы с языковыми ключами в существующих моделях
        /// </summary>
        public static void DemonstrateLanguageIntegration()
        {
            // Инициализация сервисов
            var localizationService = new LocalizationService();
            localizationService.LoadTranslations("Language.txt");
            
            var languageResolver = new LanguageResolver(localizationService);
            
            Console.WriteLine("=== Интеграция с существующими INI моделями ===");
            
            // Пример 1: Работа с Interface моделью
            Console.WriteLine("\n--- Interface модель ---");
            var interfaceModel = new Interface
            {
                EnableUIModification = true,
                SlimCursor = false,
                BlackBars = true,
                Console = true,
                Minimap = true
            };
            
            // Получаем название секции
            var sectionTitle = languageResolver.GetTextForClass(typeof(Interface), "RU");
            Console.WriteLine($"Секция: {sectionTitle}");
            
            // Получаем метаданные о языковых ключах
            var metadata = languageResolver.GetLanguageKeyMetadata(interfaceModel);
            Console.WriteLine($"Класс имеет языковой ключ: {metadata.ClassLanguageKey}");
            Console.WriteLine($"Количество свойств с языковыми ключами: {metadata.PropertyLanguageKeys.Count}");
            
            // Выводим все свойства с их локализованными названиями
            foreach (var kvp in metadata.PropertyLanguageKeys)
            {
                var property = kvp.Key;
                var langInfo = kvp.Value;
                var localizedName = languageResolver.GetText(langInfo.Key, "RU");
                var value = property.GetValue(interfaceModel);
                
                Console.WriteLine($"  {property.Name}: {localizedName} = {value}");
            }
            
            // Пример 2: Работа с Graphics моделью
            Console.WriteLine("\n--- Graphics модель ---");
            var graphicsModel = new Graphics
            {
                FpsUnlocker = true,
                FpsLimit = 144,
                ActiveInLobby = true,
                UnlockFrameBuffer = false,
                AutoUpdate = true
            };
            
            localizationService.CurrentLanguage = "EN";
            var graphicsMetadata = languageResolver.GetLanguageKeyMetadata(graphicsModel);
            
            Console.WriteLine($"Graphics section (EN): {languageResolver.GetTextForClass(typeof(Graphics), "EN")}");
            foreach (var kvp in graphicsMetadata.PropertyLanguageKeys)
            {
                var property = kvp.Key;
                var langInfo = kvp.Value;
                var localizedName = languageResolver.GetText(langInfo.Key, "EN");
                var value = property.GetValue(graphicsModel);
                
                Console.WriteLine($"  {property.Name}: {localizedName} = {value}");
            }
            
            // Пример 3: Работа с BuffUi моделью
            Console.WriteLine("\n--- BuffUi модель ---");
            var buffUiModel = new BuffUi
            {
                Enable = true,
                UpgradedBuffBar = true,
                DrawBuffDuration = true,
                ShowIndicator = false,
                RefreshTimeMs = 100,
                TextSize = 1.2
            };
            
            localizationService.CurrentLanguage = "RU";
            var buffMetadata = languageResolver.GetLanguageKeyMetadata(buffUiModel);
            
            Console.WriteLine($"BuffUI секция (RU): {languageResolver.GetTextForClass(typeof(BuffUi), "RU")}");
            foreach (var kvp in buffMetadata.PropertyLanguageKeys)
            {
                var property = kvp.Key;
                var langInfo = kvp.Value;
                var localizedName = languageResolver.GetText(langInfo.Key, "RU");
                var value = property.GetValue(buffUiModel);
                
                Console.WriteLine($"  {property.Name}: {localizedName} = {value}");
            }
            
            // Пример 4: Полная конфигурация WFE
            Console.WriteLine("\n--- Полная конфигурация WFE ---");
            var wfeConfig = new WfePresetConfig();
            
            // Получаем все модели с языковыми аннотациями
            var modelsWithLanguageKeys = new object[]
            {
                wfeConfig.Interface,
                wfeConfig.Display,
                wfeConfig.BuffUI,
                wfeConfig.CustomHealthManaText,
                wfeConfig.Settings
            };
            
            foreach (var model in modelsWithLanguageKeys)
            {
                if (languageResolver.HasLanguageAnnotations(model))
                {
                    var modelMetadata = languageResolver.GetLanguageKeyMetadata(model);
                    var sectionName = languageResolver.GetTextForClass(model.GetType(), "RU");
                    Console.WriteLine($"\n{model.GetType().Name}: {sectionName}");
                    Console.WriteLine($"  Свойств с языковыми ключами: {modelMetadata.PropertyLanguageKeys.Count}");
                }
            }
        }
        
        /// <summary>
        /// Демонстрация динамического создания UI форм на основе языковых ключей
        /// </summary>
        public static void DemonstrateDynamicUIGeneration()
        {
            var localizationService = new LocalizationService();
            localizationService.LoadTranslations("Language.txt");
            
            var languageResolver = new LanguageResolver(localizationService);
            
            Console.WriteLine("\n=== Динамическое создание UI форм ===");
            
            var interfaceModel = new Interface();
            var metadata = languageResolver.GetLanguageKeyMetadata(interfaceModel);
            
            // Переключаемся между языками для демонстрации
            foreach (var language in new[] { "RU", "EN" })
            {
                Console.WriteLine($"\n--- Форма на языке: {language} ---");
                localizationService.CurrentLanguage = language;
                
                var sectionTitle = languageResolver.GetTextForClass(typeof(Interface), language);
                Console.WriteLine($"[{sectionTitle}]");
                
                foreach (var kvp in metadata.PropertyLanguageKeys)
                {
                    var property = kvp.Key;
                    var langInfo = kvp.Value;
                    var localizedName = languageResolver.GetText(langInfo.Key, language);
                    var uiCategory = langInfo.UICategory ?? "Unknown";
                    
                    // Имитация создания UI элемента
                    Console.WriteLine($"  {uiCategory}: [{localizedName}] (Property: {property.Name})");
                }
            }
        }
        
        /// <summary>
        /// Демонстрация поиска отсутствующих переводов
        /// </summary>
        public static void DemonstrateMissingTranslationsCheck()
        {
            var localizationService = new LocalizationService();
            localizationService.LoadTranslations("Language.txt");
            
            var languageResolver = new LanguageResolver(localizationService);
            
            Console.WriteLine("\n=== Проверка отсутствующих переводов ===");
            
            var models = new object[]
            {
                new Interface(),
                new Graphics(),
                new BuffUi(),
                new Functions(),
                new CustomHealthManaText()
            };
            
            var languages = new[] { "RU", "EN", "DE", "ES" };
            
            foreach (var model in models)
            {
                if (!languageResolver.HasLanguageAnnotations(model)) continue;
                
                var metadata = languageResolver.GetLanguageKeyMetadata(model);
                var modelName = model.GetType().Name;
                
                Console.WriteLine($"\n--- {modelName} ---");
                
                // Проверяем ключ класса
                if (!string.IsNullOrEmpty(metadata.ClassLanguageKey))
                {
                    foreach (var lang in languages)
                    {
                        var hasTranslation = localizationService.HasTranslation(metadata.ClassLanguageKey, lang);
                        if (!hasTranslation)
                        {
                            Console.WriteLine($"  ОТСУТСТВУЕТ: {metadata.ClassLanguageKey} для {lang}");
                        }
                    }
                }
                
                // Проверяем ключи свойств
                foreach (var kvp in metadata.PropertyLanguageKeys)
                {
                    var property = kvp.Key;
                    var langInfo = kvp.Value;
                    
                    foreach (var lang in languages)
                    {
                        var hasTranslation = localizationService.HasTranslation(langInfo.Key, lang);
                        if (!hasTranslation)
                        {
                            Console.WriteLine($"  ОТСУТСТВУЕТ: {langInfo.Key} ({property.Name}) для {lang}");
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Демонстрация валидации языковых ключей
        /// </summary>
        public static void DemonstrateLanguageKeyValidation()
        {
            var localizationService = new LocalizationService();
            localizationService.LoadTranslations("Language.txt");
            
            var languageResolver = new LanguageResolver(localizationService);
            
            Console.WriteLine("\n=== Валидация языковых ключей ===");
            
            var allKeys = localizationService.GetAllKeys();
            Console.WriteLine($"Всего ключей в Language.txt: {allKeys.Count}");
            
            var models = new object[]
            {
                new Interface(),
                new Graphics(),
                new BuffUi(),
                new Functions(),
                new CustomHealthManaText()
            };
            
            var usedKeys = new System.Collections.Generic.HashSet<string>();
            
            foreach (var model in models)
            {
                if (!languageResolver.HasLanguageAnnotations(model)) continue;
                
                var metadata = languageResolver.GetLanguageKeyMetadata(model);
                
                // Добавляем ключ класса
                if (!string.IsNullOrEmpty(metadata.ClassLanguageKey))
                {
                    usedKeys.Add(metadata.ClassLanguageKey);
                }
                
                // Добавляем ключи свойств
                foreach (var kvp in metadata.PropertyLanguageKeys)
                {
                    usedKeys.Add(kvp.Value.Key);
                }
            }
            
            Console.WriteLine($"Ключей используется в моделях: {usedKeys.Count}");
            
            // Находим неиспользуемые ключи
            var unusedKeys = allKeys.Except(usedKeys).ToList();
            Console.WriteLine($"Неиспользуемых ключей: {unusedKeys.Count}");
            
            if (unusedKeys.Count > 0)
            {
                Console.WriteLine("Неиспользуемые ключи:");
                foreach (var key in unusedKeys.Take(10)) // Показываем только первые 10
                {
                    Console.WriteLine($"  - {key}");
                }
                if (unusedKeys.Count > 10)
                {
                    Console.WriteLine($"  ... и еще {unusedKeys.Count - 10} ключей");
                }
            }
        }
    }
}
