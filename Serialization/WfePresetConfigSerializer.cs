using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using IrinaBot.WfeService.Attributes;
using IrinaBot.WfeService.Bindings;
using IrinaBot.WfeService.Models;
using IrinaBot.WfeService.Utils;

namespace IrinaBot.WfeService.Serialization
{
    /// <summary>
    /// Сериализатор конфигурации INI
    /// </summary>
    public static class WfePresetConfigSerializer
    {
        private static readonly Type IniAttrType = typeof(IniAttribute);

        // ======== ПУБЛИЧНЫЕ API ========
        public static WfePresetConfig LoadFromFile(string path)
        {
            var text = File.ReadAllText(path, Encoding.UTF8);
            return LoadFromString(text);
        }

        public static WfePresetConfig LoadFromString(string iniText)
        {
            var doc = IniDocument.Parse(iniText);
            var cfg = new WfePresetConfig();
            PopulateObjectFromIni(cfg, doc);
            // Специальные контейнеры (ячейки):
            ReadKeySmartcastBlocks(cfg, doc);
            ReadHeroBindCells(cfg, doc);
            ReadRegenTextConfigs(cfg, doc);
            ReadQuickChatItems(cfg, doc);
            return cfg;
        }

        public static void SaveToFile(string path, WfePresetConfig cfg, IniSaveOptions? options = null)
        {
            var txt = SaveToString(cfg, options);
            File.WriteAllText(path, txt, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }

        public static string SaveToString(WfePresetConfig cfg, IniSaveOptions? options = null)
        {
            options ??= new IniSaveOptions();
            var doc = new IniDocument();

            // Обычные помеченные свойства
            ApplyObjectToIni(cfg, doc, options);
            // Спец. контенты
            WriteKeySmartcastBlocks(cfg, doc, options);
            WriteHeroBindCells(cfg, doc, options);
            WriteRegenTextConfigs(cfg, doc, options);
            WriteQuickChatItems(cfg, doc, options);

            return doc.ToString();
        }

        // ======== ЧТЕНИЕ ========
        private static void PopulateObjectFromIni(object obj, IniDocument doc)
        {
            if (obj == null) return;
            var t = obj.GetType();
            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                // Пропускаем спец-контейнеры; их обработаем отдельно
                if (IsKeySmartcastContainer(p) || IsRegenTextConfigContainer(p) || IsQuickChatContainer(p))
                    continue;

                var ini = (Attribute?)p.GetCustomAttributes(IniAttrType, inherit: true).FirstOrDefault();
                if (ini is IniAttribute ia)
                {
                    var raw = doc.Get(ia.Section, ia.Key);
                    if (!p.CanWrite) continue;
                    if (p.PropertyType == typeof(string))
                    {
                        p.SetValue(obj, raw ?? string.Empty);
                    }
                    else if (p.PropertyType == typeof(bool))
                    {
                        p.SetValue(obj, IniConv.ToBool(raw));
                    }
                    else if (p.PropertyType == typeof(int))
                    {
                        p.SetValue(obj, IniConv.ToInt(raw));
                    }
                    else if (p.PropertyType == typeof(double))
                    {
                        p.SetValue(obj, IniConv.ToDouble(raw));
                    }
                    else
                    {
                        // сложный тип с собственными атрибутами
                        var nested = p.GetValue(obj) ?? Activator.CreateInstance(p.PropertyType)!;
                        PopulateObjectFromIni(nested, doc);
                        p.SetValue(obj, nested);
                    }
                }
                else
                {
                    // нет атрибута — возможно сложный тип (вложенный контейнер)
                    if (p.PropertyType.IsClass && p.PropertyType != typeof(string))
                    {
                        var nested = p.GetValue(obj) ?? Activator.CreateInstance(p.PropertyType)!;
                        PopulateObjectFromIni(nested, doc);
                        p.SetValue(obj, nested);
                    }
                }
            }
        }

        private static void ReadKeySmartcastBlocks(WfePresetConfig cfg, IniDocument doc)
        {
            // Ability/Item/Spellbook/NeutralShop
            ReadKeySmartcastContainer(cfg.Keys.AbilityBinds, doc);
            ReadKeySmartcastContainer(cfg.Keys.ItemBinds, doc);
            ReadKeySmartcastContainer(cfg.Keys.SpellbookBinds, doc);
            ReadKeySmartcastContainer(cfg.Keys.NeutralShopBinds, doc);
        }

        private static void ReadKeySmartcastContainer(object? container, IniDocument doc)
        {
            if (container == null) return;
            var t = container.GetType();
            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (p.PropertyType != typeof(KeySmartcastCell)) continue;
                var slot = p.Name; // e.g. A_X0Y0, I_X1Y2, SA_X0Y1, NS_X3Y2
                var cell = p.GetValue(container) as KeySmartcastCell ?? new KeySmartcastCell();
                cell.Key = doc.Get("KEYBINDS", slot) ?? string.Empty;
                cell.Smartcast = IniConv.ToBool(doc.Get("SMARTCAST", slot));
                p.SetValue(container, cell);
            }
        }

        private static void ReadHeroBindCells(WfePresetConfig cfg, IniDocument doc)
        {
            var hb = cfg.Keys.HeroBinds;
            if (hb == null) return;
            var t = hb.GetType();
            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (p.PropertyType != typeof(HeroBindCell)) continue;
                var m = System.Text.RegularExpressions.Regex.Match(p.Name, @"^Slot(\d+)$");
                if (!m.Success) continue;
                var idx = m.Groups[1].Value;
                var cell = p.GetValue(hb) as HeroBindCell ?? new HeroBindCell();
                cell.Key = doc.Get("HEROBINDS", $"KEY_{idx}") ?? string.Empty;
                cell.MoveCamera = IniConv.ToBool(doc.Get("HEROBINDS", $"MOVECAMERA_{idx}"));
                p.SetValue(hb, cell);
            }
        }

        private static void ReadRegenTextConfigs(WfePresetConfig cfg, IniDocument doc)
        {
            var healthManaText = cfg.CustomHealthManaText;
            if (healthManaText == null) return;

            // Читаем HealthRegen
            healthManaText.HealthRegen.ShowRegen = IniConv.ToBool(doc.Get("CUSTOM_HEALTH", "SHOWREGEN"));
            healthManaText.HealthRegen.Colour = doc.Get("CUSTOM_HEALTH", "COLOUR") ?? "0x00000000";

            // Читаем ManaRegen
            healthManaText.ManaRegen.ShowRegen = IniConv.ToBool(doc.Get("CUSTOM_MANA", "SHOWREGEN"));
            healthManaText.ManaRegen.Colour = doc.Get("CUSTOM_MANA", "COLOUR") ?? "0xFF0000FF";
        }

        // ======== ЗАПИСЬ ========
        private static void ApplyObjectToIni(object obj, IniDocument doc, IniSaveOptions opt)
        {
            if (obj == null) return;
            var t = obj.GetType();
            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                // спец-контейнеры пропускаем, они заполняются отдельно
                if (IsKeySmartcastContainer(p) || IsRegenTextConfigContainer(p) || IsQuickChatContainer(p))
                    continue;

                var ini = (Attribute?)p.GetCustomAttributes(IniAttrType, inherit: true).FirstOrDefault();
                if (ini is IniAttribute ia)
                {
                    var val = p.GetValue(obj);
                    if (p.PropertyType == typeof(string))
                    {
                        doc.Set(ia.Section, ia.Key, (string?)val ?? string.Empty);
                    }
                    else if (p.PropertyType == typeof(bool))
                    {
                        var s = IniConv.FromBool((bool)(val ?? false), ia.Section, ia.Key, opt);
                        doc.Set(ia.Section, ia.Key, s);
                    }
                    else if (p.PropertyType == typeof(int))
                    {
                        doc.Set(ia.Section, ia.Key, IniConv.FromNumber((int)(val ?? 0), opt.Culture));
                    }
                    else if (p.PropertyType == typeof(double))
                    {
                        doc.Set(ia.Section, ia.Key, IniConv.FromNumber((double)(val ?? 0d), opt.Culture));
                    }
                    else if (val != null)
                    {
                        // вложенный объект — рекурсивно
                        ApplyObjectToIni(val, doc, opt);
                    }
                }
                else
                {
                    // вложенный контейнер без своих атрибутов
                    var val = p.GetValue(obj);
                    if (val != null && p.PropertyType.IsClass && p.PropertyType != typeof(string))
                        ApplyObjectToIni(val, doc, opt);
                }
            }
        }

        private static void WriteKeySmartcastBlocks(WfePresetConfig cfg, IniDocument doc, IniSaveOptions opt)
        {
            WriteKeySmartcastContainer(cfg.Keys.AbilityBinds, doc, opt);
            WriteKeySmartcastContainer(cfg.Keys.ItemBinds, doc, opt);
            WriteKeySmartcastContainer(cfg.Keys.SpellbookBinds, doc, opt);
            WriteKeySmartcastContainer(cfg.Keys.NeutralShopBinds, doc, opt);
        }

        private static void WriteKeySmartcastContainer(object? container, IniDocument doc, IniSaveOptions opt)
        {
            if (container == null) return;
            var t = container.GetType();
            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (p.PropertyType != typeof(KeySmartcastCell)) continue;
                var slot = p.Name; // имя свойства = ключ в [KEYBINDS]/[SMARTCAST]
                var cell = p.GetValue(container) as KeySmartcastCell ?? new KeySmartcastCell();
                doc.Set("KEYBINDS", slot, cell.Key ?? string.Empty);
                doc.Set("SMARTCAST", slot, IniConv.FromBool(cell.Smartcast, "SMARTCAST", slot, opt));
            }
        }

        private static void WriteHeroBindCells(WfePresetConfig cfg, IniDocument doc, IniSaveOptions opt)
        {
            var hb = cfg.Keys.HeroBinds;
            if (hb == null) return;
            var t = hb.GetType();
            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (p.PropertyType != typeof(HeroBindCell)) continue;
                var m = System.Text.RegularExpressions.Regex.Match(p.Name, @"^Slot(\d+)$");
                if (!m.Success) continue;
                var idx = m.Groups[1].Value;
                var cell = p.GetValue(hb) as HeroBindCell ?? new HeroBindCell();
                doc.Set("HEROBINDS", $"KEY_{idx}", cell.Key ?? string.Empty);
                doc.Set("HEROBINDS", $"MOVECAMERA_{idx}", IniConv.FromBool(cell.MoveCamera, "HEROBINDS", $"MOVECAMERA_{idx}", opt));
            }
        }

        private static void WriteRegenTextConfigs(WfePresetConfig cfg, IniDocument doc, IniSaveOptions opt)
        {
            var healthManaText = cfg.CustomHealthManaText;
            if (healthManaText == null) return;

            // Записываем HealthRegen
            doc.Set("CUSTOM_HEALTH", "SHOWREGEN", IniConv.FromBool(healthManaText.HealthRegen.ShowRegen, "CUSTOM_HEALTH", "SHOWREGEN", opt));
            doc.Set("CUSTOM_HEALTH", "COLOUR", healthManaText.HealthRegen.Colour ?? "0x00000000");

            // Записываем ManaRegen
            doc.Set("CUSTOM_MANA", "SHOWREGEN", IniConv.FromBool(healthManaText.ManaRegen.ShowRegen, "CUSTOM_MANA", "SHOWREGEN", opt));
            doc.Set("CUSTOM_MANA", "COLOUR", healthManaText.ManaRegen.Colour ?? "0xFF0000FF");
        }

        // ======== УТИЛИТЫ ========
        private static bool IsKeySmartcastContainer(PropertyInfo p)
        {
            var pt = p.PropertyType;
            // Контейнеры, где поля — KeySmartcastCell
            return pt == typeof(AbilityBinds) || pt == typeof(ItemBinds) || pt == typeof(SpellbookBinds) || pt == typeof(NeutralShopBinds);
        }

        private static bool IsHeroBindContainer(PropertyInfo p)
        {
            return p.PropertyType == typeof(HeroBinds);
        }

        private static bool IsRegenTextConfigContainer(PropertyInfo p)
        {
            return p.PropertyType == typeof(RegenTextConfig);
        }

        private static bool IsQuickChatContainer(PropertyInfo p)
        {
            return p.PropertyType == typeof(QuickChat);
        }

        private static void ReadQuickChatItems(WfePresetConfig cfg, IniDocument doc)
        {
            var quickChat = cfg.QuickChat;
            if (quickChat == null) return;

            quickChat.Items.Clear();
            
            // Читаем элементы пока есть Key{i} и Msg{i}
            for (int i = 0; i < 1000; i++) // ограничиваем разумным количеством
            {
                var keyName = $"Key{i}";
                var msgName = $"Msg{i}";
                
                var key = doc.Get("QUICKCHAT", keyName);
                var msg = doc.Get("QUICKCHAT", msgName);
                
                // Если нет ключа - прекращаем чтение
                if (string.IsNullOrEmpty(key)) break;
                
                quickChat.Items.Add(new QuickChatItem(key, msg ?? ""));
            }
        }

        private static void WriteQuickChatItems(WfePresetConfig cfg, IniDocument doc, IniSaveOptions opt)
        {
            var quickChat = cfg.QuickChat;
            if (quickChat == null) return;

            // Записываем все элементы
            for (int i = 0; i < quickChat.Items.Count; i++)
            {
                var item = quickChat.Items[i];
                doc.Set("QUICKCHAT", $"Key{i}", item.Key ?? "");
                doc.Set("QUICKCHAT", $"Msg{i}", item.Message ?? "");
            }
        }
    }
}