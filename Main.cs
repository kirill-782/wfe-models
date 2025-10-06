using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using IrinaBot.WfeService.Attributes;
using IrinaBot.WfeService.Models;
using IrinaBot.WfeService.Bindings;

namespace IrinaBot.WfeService
{
    /// <summary>
    /// Делегат для создания WfeOtherOptions на основе Ini атрибута и имени свойства
    /// </summary>
    /// <param name="iniAttribute">Ini атрибут с секцией и ключом</param>
    /// <param name="propertyName">Имя свойства</param>
    /// <returns>WfeOtherOptions для добавления в коллекцию или null для пропуска</returns>
    public delegate WfeOtherOptions IniPropertyProcessor(IniAttribute iniAttribute, string propertyName);

    public class WfeOtherOptions
    {
        public bool IsEnabled { get; set; }

        public string DisplayName { get; set; }

        public object Value { get; set; }

        public WfeOtherOptions Parent { get; set; }

        public GroupLevel Group { get; set; }


        public class GroupLevel
        {
            public object FirstLevel { get; set; }
            public object SecondLevel { get; set; }
            public object ThirdLevel { get; set; }
        }
    }

    /// <summary>
    /// Утилитарный класс для обработки моделей с Ini атрибутами
    /// 
    /// Пример использования:
    /// <code>
    /// var functions = new Functions();
    /// 
    /// IniPropertyProcessor processor = (iniAttr, propName) => 
    /// {
    ///     // Игнорируем некоторые свойства
    ///     if (propName == "LegacyConfig" || propName == "FastMenu") 
    ///         return null;
    ///         
    ///     return new WfeOtherOptions
    ///     {
    ///         IsEnabled = true,
    ///         DisplayName = $"{iniAttr.Section}_{iniAttr.Key}",
    ///         Group = new WfeOtherOptions.GroupLevel { FirstLevel = "Settings" }
    ///     };
    /// };
    /// 
    /// var options = ModelProcessor.ProcessModel(functions, processor);
    /// </code>
    /// </summary>
    public static class ModelProcessor
    {
        /// <summary>
        /// Обрабатывает модель, создавая список WfeOtherOptions на основе свойств с Ini атрибутами
        /// </summary>
        /// <typeparam name="T">Тип модели для обработки</typeparam>
        /// <param name="model">Экземпляр модели</param>
        /// <param name="propertyProcessor">Делегат для создания WfeOtherOptions</param>
        /// <returns>Коллекция WfeOtherOptions</returns>
        public static ObservableCollection<WfeOtherOptions> ProcessModel<T>(
            T model,
            IniPropertyProcessor propertyProcessor) where T : class
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (propertyProcessor == null)
                throw new ArgumentNullException(nameof(propertyProcessor));

            var result = new ObservableCollection<WfeOtherOptions>();
            var modelType = typeof(T);

            // Получаем все публичные свойства экземпляра
            var properties = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                // Ищем Ini атрибут
                var iniAttribute = property.GetCustomAttribute<IniAttribute>();
                if (iniAttribute == null)
                    continue;

                // Вызываем делегат для обработки свойства
                var option = propertyProcessor(iniAttribute, property.Name);
                
                // Если делегат вернул не null, добавляем в коллекцию
                if (option != null)
                {
                    result.Add(option);
                }
            }

            return result;
        }


    }
}
