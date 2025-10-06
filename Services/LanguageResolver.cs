using System;
using System.Collections.Generic;
using System.Reflection;
using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Services
{
    /// <summary>
    /// Сервис для получения языковых строк по ключам из аннотаций LanguageKeyAttribute
    /// </summary>
    public sealed class LanguageResolver
    {
        private readonly LocalizationService _localizationService;

        public LanguageResolver(LocalizationService localizationService)
        {
            _localizationService = localizationService ?? throw new ArgumentNullException(nameof(localizationService));
        }

        /// <summary>
        /// Получить языковую строку для свойства по его аннотации LanguageKeyAttribute
        /// </summary>
        /// <param name="property">Свойство с аннотацией LanguageKeyAttribute</param>
        /// <param name="language">Язык (если не указан, используется текущий)</param>
        /// <returns>Локализованная строка или имя свойства, если аннотация отсутствует</returns>
        public string GetTextForProperty(PropertyInfo property, string? language = null)
        {
            if (property == null)
                throw new ArgumentNullException(nameof(property));

            var languageKeyAttr = property.GetCustomAttribute<LanguageKeyAttribute>();
            if (languageKeyAttr != null)
            {
                return _localizationService.GetText(languageKeyAttr.Key, language);
            }

            // Если аннотация отсутствует, возвращаем имя свойства
            return property.Name;
        }

        /// <summary>
        /// Получить языковую строку для класса по его аннотации LanguageKeyAttribute
        /// </summary>
        /// <param name="type">Тип с аннотацией LanguageKeyAttribute</param>
        /// <param name="language">Язык (если не указан, используется текущий)</param>
        /// <returns>Локализованная строка или имя типа, если аннотация отсутствует</returns>
        public string GetTextForClass(Type type, string? language = null)
        {
            if (type == null)
                throw new ArgumentNullException(nameof(type));

            var languageKeyAttr = type.GetCustomAttribute<LanguageKeyAttribute>();
            if (languageKeyAttr != null)
            {
                return _localizationService.GetText(languageKeyAttr.Key, language);
            }

            // Если аннотация отсутствует, возвращаем имя типа
            return type.Name;
        }

        /// <summary>
        /// Получить языковую строку для объекта по ключу из аннотации его класса
        /// </summary>
        /// <param name="obj">Объект</param>
        /// <param name="language">Язык (если не указан, используется текущий)</param>
        /// <returns>Локализованная строка</returns>
        public string GetTextForObject(object obj, string? language = null)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            return GetTextForClass(obj.GetType(), language);
        }

        /// <summary>
        /// Получить языковую строку напрямую по ключу
        /// </summary>
        /// <param name="key">Ключ языковой строки</param>
        /// <param name="language">Язык (если не указан, используется текущий)</param>
        /// <returns>Локализованная строка</returns>
        public string GetText(string key, string? language = null)
        {
            return _localizationService.GetText(key, language);
        }

        /// <summary>
        /// Получить все свойства объекта с их языковыми строками
        /// </summary>
        /// <param name="obj">Объект</param>
        /// <param name="language">Язык (если не указан, используется текущий)</param>
        /// <returns>Словарь свойство -> локализованная строка</returns>
        public Dictionary<PropertyInfo, string> GetAllPropertyTexts(object obj, string? language = null)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            var result = new Dictionary<PropertyInfo, string>();
            var type = obj.GetType();
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                var localizedText = GetTextForProperty(property, language);
                result[property] = localizedText;
            }

            return result;
        }

        /// <summary>
        /// Получить метаданные о языковых ключах в объекте
        /// </summary>
        /// <param name="obj">Объект</param>
        /// <returns>Информация о языковых ключах</returns>
        public LanguageKeyMetadata GetLanguageKeyMetadata(object obj)
        {
            if (obj == null)
                throw new ArgumentNullException(nameof(obj));

            var type = obj.GetType();
            var metadata = new LanguageKeyMetadata
            {
                ObjectType = type,
                ObjectName = type.Name
            };

            // Получаем информацию о классе
            var classLanguageKeyAttr = type.GetCustomAttribute<LanguageKeyAttribute>();
            if (classLanguageKeyAttr != null)
            {
                metadata.ClassLanguageKey = classLanguageKeyAttr.Key;
                metadata.ClassDescription = classLanguageKeyAttr.Description;
                metadata.ClassUICategory = classLanguageKeyAttr.UICategory;
            }

            // Получаем информацию о свойствах
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var property in properties)
            {
                var languageKeyAttr = property.GetCustomAttribute<LanguageKeyAttribute>();
                if (languageKeyAttr != null)
                {
                    metadata.PropertyLanguageKeys[property] = new PropertyLanguageKeyInfo
                    {
                        Key = languageKeyAttr.Key,
                        Description = languageKeyAttr.Description,
                        UICategory = languageKeyAttr.UICategory
                    };
                }
            }

            return metadata;
        }

        /// <summary>
        /// Проверить, есть ли у объекта языковые аннотации
        /// </summary>
        /// <param name="obj">Объект</param>
        /// <returns>True, если есть хотя бы одна аннотация LanguageKeyAttribute</returns>
        public bool HasLanguageAnnotations(object obj)
        {
            if (obj == null) return false;

            var type = obj.GetType();

            // Проверяем класс
            if (type.GetCustomAttribute<LanguageKeyAttribute>() != null)
                return true;

            // Проверяем свойства
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var property in properties)
            {
                if (property.GetCustomAttribute<LanguageKeyAttribute>() != null)
                    return true;
            }

            return false;
        }
    }

    /// <summary>
    /// Метаданные о языковых ключах в объекте
    /// </summary>
    public sealed class LanguageKeyMetadata
    {
        /// <summary>
        /// Тип объекта
        /// </summary>
        public Type ObjectType { get; set; } = null!;

        /// <summary>
        /// Имя объекта
        /// </summary>
        public string ObjectName { get; set; } = string.Empty;

        /// <summary>
        /// Языковой ключ класса (если есть)
        /// </summary>
        public string? ClassLanguageKey { get; set; }

        /// <summary>
        /// Описание класса
        /// </summary>
        public string? ClassDescription { get; set; }

        /// <summary>
        /// UI категория класса
        /// </summary>
        public string? ClassUICategory { get; set; }

        /// <summary>
        /// Языковые ключи свойств
        /// </summary>
        public Dictionary<PropertyInfo, PropertyLanguageKeyInfo> PropertyLanguageKeys { get; set; } = new();
    }

    /// <summary>
    /// Информация о языковом ключе свойства
    /// </summary>
    public sealed class PropertyLanguageKeyInfo
    {
        /// <summary>
        /// Ключ языковой строки
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Описание
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// UI категория
        /// </summary>
        public string? UICategory { get; set; }
    }
}
