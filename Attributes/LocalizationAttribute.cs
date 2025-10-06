using System;

namespace IrinaBot.WfeService.Attributes
{
    /// <summary>
    /// Атрибут для привязки свойств к ключам локализации
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Class, AllowMultiple = false)]
    public sealed class LocalizationAttribute : Attribute
    {
        /// <summary>
        /// Ключ локализации (например, "Progress", "NewVersionAvailable")
        /// </summary>
        public string Key { get; }

        /// <summary>
        /// Описание для разработчиков (необязательно)
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Категория локализации (например, "UI", "Messages", "Settings")
        /// </summary>
        public string? Category { get; set; }

        public LocalizationAttribute(string key)
        {
            Key = key ?? throw new ArgumentNullException(nameof(key));
        }
    }
}
