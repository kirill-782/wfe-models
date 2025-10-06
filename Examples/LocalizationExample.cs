using System;
using IrinaBot.WfeService.Models;
using IrinaBot.WfeService.Services;

namespace IrinaBot.WfeService.Examples
{
    /// <summary>
    /// Пример использования системы локализации
    /// </summary>
    public static class LocalizationExample
    {
        /// <summary>
        /// Демонстрация работы с локализацией
        /// </summary>
        public static void DemonstrateLocalization()
        {
            // Создаем сервис локализации
            var localizationService = new LocalizationService();
            
            // Загружаем переводы из XML файла
            localizationService.LoadTranslations("Language.txt");
            
            // Устанавливаем русский язык
            localizationService.CurrentLanguage = "RU";
            
            // Пример 1: Прямое получение переводов
            Console.WriteLine("=== Прямое получение переводов ===");
            Console.WriteLine($"Progress (RU): {localizationService.GetText("Progress")}");
            Console.WriteLine($"Progress (EN): {localizationService.GetText("Progress", "EN")}");
            Console.WriteLine($"Save (RU): {localizationService.GetText("Save")}");
            
            // Пример 2: Использование статических строк
            Console.WriteLine("\n=== Использование статических строк ===");
            var progressString = LocalizationStrings.General.Progress;
            Console.WriteLine($"Progress Key: {progressString.Key}");
            Console.WriteLine($"Progress RU: {progressString.Russian}");
            Console.WriteLine($"Progress EN: {progressString.English}");
            Console.WriteLine($"Progress Current: {progressString.GetText(localizationService.CurrentLanguage)}");
            
            // Пример 3: Локализация объектов через атрибуты
            Console.WriteLine("\n=== Локализация объектов через атрибуты ===");
            var interfaceConfig = new LocalizedInterface();
            
            // До локализации
            Console.WriteLine($"Before localization - Console: {interfaceConfig.ConsoleLabel}");
            
            // Применяем локализацию для русского языка
            localizationService.LocalizeObject(interfaceConfig, "RU");
            Console.WriteLine($"After RU localization - Console: {interfaceConfig.ConsoleLabel}");
            
            // Применяем локализацию для английского языка
            localizationService.LocalizeObject(interfaceConfig, "EN");
            Console.WriteLine($"After EN localization - Console: {interfaceConfig.ConsoleLabel}");
            
            // Пример 4: Работа с графическими настройками
            Console.WriteLine("\n=== Локализация графических настроек ===");
            var graphicsConfig = new LocalizedGraphics
            {
                FpsUnlocker = true,
                FpsLimit = 144,
                ActiveInLobby = true
            };
            
            // Локализуем на русский
            localizationService.LocalizeObject(graphicsConfig, "RU");
            Console.WriteLine($"FPS Unlocker (RU): {graphicsConfig.FpsUnlockerLabel}");
            Console.WriteLine($"FPS Limit (RU): {graphicsConfig.FpsLimitLabel}");
            Console.WriteLine($"Actual FPS Limit value: {graphicsConfig.FpsLimit}");
            
            // Пример 5: Проверка доступности переводов
            Console.WriteLine("\n=== Проверка доступности переводов ===");
            Console.WriteLine($"Has 'Progress' in RU: {localizationService.HasTranslation("Progress", "RU")}");
            Console.WriteLine($"Has 'NonExistent' in RU: {localizationService.HasTranslation("NonExistent", "RU")}");
            Console.WriteLine($"Available languages: {string.Join(", ", localizationService.AvailableLanguages)}");
            
            // Пример 6: Динамическое добавление переводов
            Console.WriteLine("\n=== Динамическое добавление переводов ===");
            localizationService.SetTranslation("CustomKey", "RU", "Пользовательский текст");
            localizationService.SetTranslation("CustomKey", "EN", "Custom text");
            
            Console.WriteLine($"Custom text (RU): {localizationService.GetText("CustomKey", "RU")}");
            Console.WriteLine($"Custom text (EN): {localizationService.GetText("CustomKey", "EN")}");
        }
        
        /// <summary>
        /// Демонстрация работы с различными конфигурациями
        /// </summary>
        public static void DemonstrateConfigurationLocalization()
        {
            var localizationService = new LocalizationService();
            localizationService.LoadTranslations("Language.txt");
            
            // Создаем полную конфигурацию WFE
            var wfeConfig = new WfePresetConfig();
            
            // Заменяем стандартные модели на локализованные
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
            
            var localizedBuffUI = new LocalizedBuffUi
            {
                Enable = true,
                UpgradedBuffBar = true,
                DrawBuffDuration = true,
                RefreshTimeMs = 100,
                TextSize = 1.2
            };
            
            // Локализуем все на русский язык
            Console.WriteLine("=== Локализация всех компонентов на русский ===");
            localizationService.CurrentLanguage = "RU";
            
            localizationService.LocalizeObject(localizedInterface);
            localizationService.LocalizeObject(localizedGraphics);
            localizationService.LocalizeObject(localizedBuffUI);
            
            // Выводим результаты
            Console.WriteLine($"Interface - Console: {localizedInterface.ConsoleLabel}");
            Console.WriteLine($"Interface - Minimap: {localizedInterface.MinimapLabel}");
            Console.WriteLine($"Graphics - FPS Unlocker: {localizedGraphics.FpsUnlockerLabel}");
            Console.WriteLine($"Graphics - Auto Update: {localizedGraphics.AutoUpdateLabel}");
            Console.WriteLine($"BuffUI - Enable: {localizedBuffUI.EnableLabel}");
            Console.WriteLine($"BuffUI - Show Indicator: {localizedBuffUI.ShowIndicatorLabel}");
            
            // Переключаем на английский
            Console.WriteLine("\n=== Переключение на английский ===");
            localizationService.CurrentLanguage = "EN";
            
            localizationService.LocalizeObject(localizedInterface);
            localizationService.LocalizeObject(localizedGraphics);
            localizationService.LocalizeObject(localizedBuffUI);
            
            Console.WriteLine($"Interface - Console: {localizedInterface.ConsoleLabel}");
            Console.WriteLine($"Interface - Minimap: {localizedInterface.MinimapLabel}");
            Console.WriteLine($"Graphics - FPS Unlocker: {localizedGraphics.FpsUnlockerLabel}");
            Console.WriteLine($"Graphics - Auto Update: {localizedGraphics.AutoUpdateLabel}");
            Console.WriteLine($"BuffUI - Enable: {localizedBuffUI.EnableLabel}");
            Console.WriteLine($"BuffUI - Show Indicator: {localizedBuffUI.ShowIndicatorLabel}");
        }
    }
}
