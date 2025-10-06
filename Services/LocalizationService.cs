using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.Linq;
using IrinaBot.WfeService.Attributes;
using IrinaBot.WfeService.Models;

namespace IrinaBot.WfeService.Services
{
    /// <summary>
    /// Сервис для работы с локализацией
    /// </summary>
    public sealed class LocalizationService
    {
        private readonly Dictionary<string, Dictionary<string, string>> _translations;
        private string _currentLanguage;

        /// <summary>
        /// Текущий язык интерфейса
        /// </summary>
        public string CurrentLanguage 
        { 
            get => _currentLanguage; 
            set => _currentLanguage = value?.ToUpperInvariant() ?? "EN"; 
        }

        /// <summary>
        /// Доступные языки
        /// </summary>
        public IReadOnlyList<string> AvailableLanguages { get; }

        public LocalizationService()
        {
            _translations = new Dictionary<string, Dictionary<string, string>>();
            _currentLanguage = "EN";
            AvailableLanguages = new[] { "EN", "RU", "SE", "DE", "VN", "CN", "KR", "ES", "PT" };
        }

        /// <summary>
        /// Загрузить переводы из XML файла Language.txt
        /// </summary>
        /// <param name="xmlFilePath">Путь к файлу Language.txt</param>
        public void LoadTranslations(string xmlFilePath)
        {
            try
            {
                var doc = XDocument.Load(xmlFilePath);
                var root = doc.Root?.Element("Translation");
                
                if (root == null)
                    throw new InvalidOperationException("Invalid XML structure: missing Translation element");

                _translations.Clear();

                foreach (var element in root.Elements())
                {
                    if (element.Name == "Locales") continue;

                    var key = element.Name.LocalName;
                    var translations = new Dictionary<string, string>();

                    foreach (var langElement in element.Elements())
                    {
                        var lang = langElement.Name.LocalName.ToUpperInvariant();
                        var text = langElement.Value;
                        translations[lang] = text;
                    }

                    if (translations.Count > 0)
                    {
                        _translations[key] = translations;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load translations from {xmlFilePath}", ex);
            }
        }

        /// <summary>
        /// Получить переведенный текст по ключу
        /// </summary>
        /// <param name="key">Ключ перевода</param>
        /// <param name="language">Язык (если не указан, используется текущий)</param>
        /// <returns>Переведенный текст или ключ, если перевод не найден</returns>
        public string GetText(string key, string? language = null)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            var lang = (language ?? _currentLanguage).ToUpperInvariant();
            
            if (_translations.TryGetValue(key, out var translations))
            {
                if (translations.TryGetValue(lang, out var text))
                    return text;
                
                // Fallback to English if requested language not found
                if (lang != "EN" && translations.TryGetValue("EN", out var englishText))
                    return englishText;
            }

            // Return key if no translation found
            return key;
        }

        /// <summary>
        /// Получить LocalizedString по ключу
        /// </summary>
        /// <param name="key">Ключ перевода</param>
        /// <returns>LocalizedString с переводами</returns>
        public LocalizedString GetLocalizedString(string key)
        {
            if (string.IsNullOrEmpty(key))
                return new LocalizedString(key, key, key);

            if (_translations.TryGetValue(key, out var translations))
            {
                var russian = translations.GetValueOrDefault("RU", key);
                var english = translations.GetValueOrDefault("EN", key);
                return new LocalizedString(key, russian, english);
            }

            return new LocalizedString(key, key, key);
        }

        /// <summary>
        /// Применить локализацию к объекту используя атрибуты LocalizationAttribute
        /// </summary>
        /// <param name="obj">Объект для локализации</param>
        /// <param name="language">Язык (если не указан, используется текущий)</param>
        public void LocalizeObject(object obj, string? language = null)
        {
            if (obj == null) return;

            var type = obj.GetType();
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                var localizationAttr = property.GetCustomAttribute<LocalizationAttribute>();
                if (localizationAttr != null && property.CanWrite && property.PropertyType == typeof(string))
                {
                    var localizedText = GetText(localizationAttr.Key, language);
                    property.SetValue(obj, localizedText);
                }
            }
        }

        /// <summary>
        /// Получить все доступные ключи переводов
        /// </summary>
        /// <returns>Коллекция ключей</returns>
        public IReadOnlyCollection<string> GetAllKeys()
        {
            return _translations.Keys;
        }

        /// <summary>
        /// Проверить, существует ли перевод для указанного ключа и языка
        /// </summary>
        /// <param name="key">Ключ перевода</param>
        /// <param name="language">Язык</param>
        /// <returns>True, если перевод существует</returns>
        public bool HasTranslation(string key, string language)
        {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(language))
                return false;

            return _translations.TryGetValue(key, out var translations) &&
                   translations.ContainsKey(language.ToUpperInvariant());
        }

        /// <summary>
        /// Добавить или обновить перевод
        /// </summary>
        /// <param name="key">Ключ перевода</param>
        /// <param name="language">Язык</param>
        /// <param name="text">Текст перевода</param>
        public void SetTranslation(string key, string language, string text)
        {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(language))
                return;

            if (!_translations.TryGetValue(key, out var translations))
            {
                translations = new Dictionary<string, string>();
                _translations[key] = translations;
            }

            translations[language.ToUpperInvariant()] = text ?? string.Empty;
        }
    }
}
