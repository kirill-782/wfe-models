using System;

namespace IrinaBot.WfeService.Attributes
{
    /// <summary>
    /// Простая аннотация: где искать значение в INI (секция/ключ).
    /// Конвертацию типов (yes/no, Off/On, 0xAARRGGBB, и т.п.) реализуйте в сериализаторе.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class IniAttribute : Attribute
    {
        public string Section { get; }
        public string Key { get; }
        public IniAttribute(string section, string key)
        {
            Section = section;
            Key = key;
        }
    }
}