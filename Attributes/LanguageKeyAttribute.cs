using System;

namespace IrinaBot.WfeService.Attributes
{
    /// <summary>
    /// Атрибут для привязки свойств к ключам языковых строк из Language.txt
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Class, AllowMultiple = false)]
    public sealed class LanguageKeyAttribute : Attribute
    {
        /// <summary>
        /// Ключ языковой строки из Language.txt (например, "Progress", "CustomHealthManaTextCB")
        /// </summary>
        public string Key { get; }

        /// <summary>
        /// Описание для разработчиков (необязательно)
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Категория UI элемента (например, "Checkbox", "Label", "Button")
        /// </summary>
        public string? UICategory { get; set; }

        public LanguageKeyAttribute(string key)
        {
            Key = key ?? throw new ArgumentNullException(nameof(key));
        }
    }
}
