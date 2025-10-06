using System;
using IrinaBot.WfeService.Models;
using IrinaBot.WfeService.Serialization;

namespace IrinaBot.WfeService.Examples
{
    /// <summary>
    /// Пример использования QuickChat конфигурации с List&lt;QuickChatItem&gt;
    /// </summary>
    public static class QuickChatExample
    {
        public static void DemonstrateQuickChatUsage()
        {
            // Создаем конфигурацию с QuickChat
            var config = new WfePresetConfig();
            
            // Настраиваем QuickChat как в требовании
            config.QuickChat.SendToAll = true;
            config.QuickChat.Items.Add(new QuickChatItem("LCtrl + A", "Test"));
            config.QuickChat.Items.Add(new QuickChatItem("LAlt + 1", "Asuna"));
            config.QuickChat.Items.Add(new QuickChatItem("F1", "Good game!"));
            config.QuickChat.Items.Add(new QuickChatItem("F2", "Well played"));

            // Сериализуем в INI
            var iniContent = WfePresetConfigSerializer.SaveToString(config);
            
            Console.WriteLine("Generated INI content for QuickChat:");
            Console.WriteLine(iniContent);

            // Пример ожидаемого вывода:
            // [QUICKCHAT]
            // SENDTOALL = yes
            // Key0 = LCtrl + A
            // Msg0 = Test
            // Key1 = LAlt + 1
            // Msg1 = Asuna
            // Key2 = F1
            // Msg2 = Good game!
            // Key3 = F2
            // Msg3 = Well played

            // Десериализация обратно
            var loadedConfig = WfePresetConfigSerializer.LoadFromString(iniContent);
            
            Console.WriteLine("\nLoaded QuickChat configuration:");
            Console.WriteLine($"SendToAll: {loadedConfig.QuickChat.SendToAll}");
            Console.WriteLine($"Items Count: {loadedConfig.QuickChat.Items.Count}");
            
            for (int i = 0; i < loadedConfig.QuickChat.Items.Count; i++)
            {
                var item = loadedConfig.QuickChat.Items[i];
                Console.WriteLine($"  Item {i}: '{item.Key}' -> '{item.Message}'");
            }
        }
        
        /// <summary>
        /// Демонстрирует программное создание QuickChat элементов
        /// </summary>
        public static void CreateQuickChatProgrammatically()
        {
            var quickChat = new QuickChat { SendToAll = true };
            
            // Добавляем стандартные фразы
            var standardPhrases = new[]
            {
                ("Ctrl + 1", "gg"),
                ("Ctrl + 2", "wp"), 
                ("Ctrl + 3", "glhf"),
                ("Ctrl + 4", "re"),
                ("Ctrl + 5", "missing"),
                ("Ctrl + 6", "care"),
                ("Ctrl + 7", "push"),
                ("Ctrl + 8", "back"),
                ("Ctrl + 9", "roshan"),
                ("Ctrl + 0", "smoke")
            };
            
            foreach (var (key, message) in standardPhrases)
            {
                quickChat.Items.Add(new QuickChatItem(key, message));
            }
            
            Console.WriteLine($"Created {quickChat.Items.Count} QuickChat items");
        }
    }
}

