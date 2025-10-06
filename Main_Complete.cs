using System.Collections.ObjectModel;
using IrinaBot.WfeService.Models;
using IrinaBot.WfeService.Bindings;

namespace IrinaBot.WfeService
{
    /// <summary>
    /// Класс для представления одного элемента конфигурации WFE
    /// </summary>
    public class WfeOption
    {
        public string Key { get; set; }
        public object Value { get; set; }
        public string ParentGroup { get; set; }
        public string ChildGroup { get; set; }
    }

    /// <summary>
    /// Основная модель представления для отображения всех настроек WfePresetConfig
    /// </summary>
    public class MainVm
    {
        public ObservableCollection<WfeOption> Rows { get; }

        /// <summary>
        /// Конструктор для рекурсивной инициализации всех элементов WfePresetConfig
        /// </summary>
        /// <param name="cfg">Конфигурация WFE для инициализации</param>
        public MainVm(WfePresetConfig cfg)
        {
            Rows = new ObservableCollection<WfeOption>();
            
            // Рекурсивная инициализация всех элементов WfePresetConfig
            InitializeSettings(cfg);
            InitializeDisplay(cfg);
            InitializeCustomHealthManaText(cfg);
            InitializeCustomBars(cfg);
            InitializeCustomIndicatorColours(cfg);
            InitializeDamageDraw(cfg);
            InitializeHotKeys(cfg);
            InitializeHeroBinds(cfg);
            InitializeAbilityBinds(cfg);
            InitializeItemBinds(cfg);
            InitializeSpellbookBinds(cfg);
            InitializeNeutralShopBinds(cfg);
            InitializeCameraSteps(cfg);
            InitializeDelay(cfg);
            InitializeCustomInterface(cfg);
        }

        /// <summary>
        /// Инициализация настроек функций [FUNCTIONS]
        /// Включает основные функции WFE: горячие клавиши, широкоэкранный режим, блокировка мыши и другие
        /// </summary>
        private void InitializeSettings(WfePresetConfig cfg)
        {
            var settings = cfg.Settings;
            
            // Основные функции
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.EnforceHotkeys", Value = settings.EnforceHotkeys });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.Widescreen", Value = settings.Widescreen });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.MouseLock", Value = settings.MouseLock });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.SinglePlayerPause", Value = settings.SinglePlayerPause });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.RemoveBLPLimit", Value = settings.RemoveBLPLimit });
            
            // Настройки автокаста
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.AutoCast", Value = settings.AutoCast });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.AutoCastMouseDelayMs", Value = settings.AutoCastMouseDelayMs });
            
            // Интерфейс и подсказки
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.InstantRightMouseClick", Value = settings.InstantRightMouseClick });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.DetailedAttackTip", Value = settings.DetailedAttackTip });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.ExtendedAttackTip", Value = settings.ExtendedAttackTip });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.DetailedDefenseTip", Value = settings.DetailedDefenseTip });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.ExtendedDefenseTip", Value = settings.ExtendedDefenseTip });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.WriteMagicResist", Value = settings.WriteMagicResist });
            
            // Дополнительные функции
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.UnlockMapSize", Value = settings.UnlockMapSize });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.LoadingNotification", Value = settings.LoadingNotification });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.FastMenu", Value = settings.FastMenu });
            Rows.Add(new WfeOption { ParentGroup = "Settings", Key = "Settings.LegacyConfig", Value = settings.LegacyConfig });
        }

        /// <summary>
        /// Инициализация настроек графики [GRAPHICS]
        /// Включает FPS разблокировку, DirectX настройки, VSync и другие графические параметры
        /// </summary>
        private void InitializeDisplay(WfePresetConfig cfg)
        {
            var display = cfg.Display;
            
            // FPS разблокировка
            Rows.Add(new WfeOption { ParentGroup = "Display", Key = "Display.FpsUnlocker", Value = display.FpsUnlocker });
            Rows.Add(new WfeOption { ParentGroup = "Display", Key = "Display.FpsType", Value = display.FpsType });
            Rows.Add(new WfeOption { ParentGroup = "Display", Key = "Display.FpsLimit", Value = display.FpsLimit });
            Rows.Add(new WfeOption { ParentGroup = "Display", Key = "Display.RefreshRate", Value = display.RefreshRate });
            Rows.Add(new WfeOption { ParentGroup = "Display", Key = "Display.ActiveInLobby", Value = display.ActiveInLobby });
            
            // Дополнительные графические настройки
            Rows.Add(new WfeOption { ParentGroup = "Display", Key = "Display.UnlockFrameBuffer", Value = display.UnlockFrameBuffer });
            Rows.Add(new WfeOption { ParentGroup = "Display", Key = "Display.FpsAdvancedInfo", Value = display.FpsAdvancedInfo });
            Rows.Add(new WfeOption { ParentGroup = "Display", Key = "Display.DirectX9", Value = display.DirectX9 });
            Rows.Add(new WfeOption { ParentGroup = "Display", Key = "Display.VSync", Value = display.VSync });
            Rows.Add(new WfeOption { ParentGroup = "Display", Key = "Display.AutoUpdate", Value = display.AutoUpdate });
        }

        /// <summary>
        /// Инициализация настроек кастомного отображения здоровья и маны [CUSTOM_HEALTH_MANA]
        /// Включает настройки отображения процентов, сокращение информации и регенерацию HP/MP
        /// </summary>
        private void InitializeCustomHealthManaText(WfePresetConfig cfg)
        {
            var healthManaText = cfg.CustomHealthManaText;
            
            // Основные настройки
            Rows.Add(new WfeOption { ParentGroup = "CustomHealthManaText", Key = "CustomHealthManaText.Enabled", Value = healthManaText.Enabled });
            Rows.Add(new WfeOption { ParentGroup = "CustomHealthManaText", Key = "CustomHealthManaText.ShowPercent", Value = healthManaText.ShowPercent });
            Rows.Add(new WfeOption { ParentGroup = "CustomHealthManaText", Key = "CustomHealthManaText.ShortenInfo", Value = healthManaText.ShortenInfo });
            Rows.Add(new WfeOption { ParentGroup = "CustomHealthManaText", Key = "CustomHealthManaText.TruncateDigits", Value = healthManaText.TruncateDigits });
            
            // Настройки регенерации здоровья
            Rows.Add(new WfeOption { ParentGroup = "CustomHealthManaText", ChildGroup = "HealthRegen", Key = "CustomHealthManaText.HealthRegen.Health_ShowRegen", Value = healthManaText.HealthRegen.Health_ShowRegen });
            Rows.Add(new WfeOption { ParentGroup = "CustomHealthManaText", ChildGroup = "HealthRegen", Key = "CustomHealthManaText.HealthRegen.Health_Colour", Value = healthManaText.HealthRegen.Health_Colour });
            
            // Настройки регенерации маны
            Rows.Add(new WfeOption { ParentGroup = "CustomHealthManaText", ChildGroup = "ManaRegen", Key = "CustomHealthManaText.ManaRegen.Mana_ShowRegen", Value = healthManaText.ManaRegen.Mana_ShowRegen });
            Rows.Add(new WfeOption { ParentGroup = "CustomHealthManaText", ChildGroup = "ManaRegen", Key = "CustomHealthManaText.ManaRegen.Mana_Colour", Value = healthManaText.ManaRegen.Mana_Colour });
        }

        /// <summary>
        /// Инициализация настроек кастомных полос [CUSTOMBARS], [HEALTHBAR], [MANABAR]
        /// Включает настройки полос здоровья и маны, их цвета и размеры
        /// </summary>
        private void InitializeCustomBars(WfePresetConfig cfg)
        {
            var customBars = cfg.CustomBars;
            
            // Основные настройки кастомных полос
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", Key = "CustomBars.Enabled", Value = customBars.Enabled });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", Key = "CustomBars.Extended", Value = customBars.Extended });
            
            // Цвета здоровья для разных типов юнитов
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", Key = "CustomBars.You", Value = customBars.You });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", Key = "CustomBars.Ally", Value = customBars.Ally });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", Key = "CustomBars.Enemy", Value = customBars.Enemy });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", Key = "CustomBars.Aggressive", Value = customBars.Aggressive });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", Key = "CustomBars.Passive", Value = customBars.Passive });
            
            // Настройки полосы здоровья
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", ChildGroup = "HealthBar", Key = "CustomBars.HealthBar.Enabled", Value = customBars.HealthBar.Enabled });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", ChildGroup = "HealthBar", Key = "CustomBars.HealthBar.ColourEnabled", Value = customBars.HealthBar.ColourEnabled });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", ChildGroup = "HealthBar", Key = "CustomBars.HealthBar.PlayerColourEnabled", Value = customBars.HealthBar.PlayerColourEnabled });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", ChildGroup = "HealthBar", Key = "CustomBars.HealthBar.Height", Value = customBars.HealthBar.Height });
            
            // Настройки полосы маны
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", ChildGroup = "ManaBar", Key = "CustomBars.ManaBar.Enabled", Value = customBars.ManaBar.Enabled });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", ChildGroup = "ManaBar", Key = "CustomBars.ManaBar.HeroOnly", Value = customBars.ManaBar.HeroOnly });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", ChildGroup = "ManaBar", Key = "CustomBars.ManaBar.Height", Value = customBars.ManaBar.Height });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", ChildGroup = "ManaBar", Key = "CustomBars.ManaBar.ColourEnabledRaw", Value = customBars.ManaBar.ColourEnabledRaw });
            Rows.Add(new WfeOption { ParentGroup = "CustomBars", ChildGroup = "ManaBar", Key = "CustomBars.ManaBar.Colour", Value = customBars.ManaBar.Colour });
        }

        /// <summary>
        /// Инициализация настроек индикаторов [INDICATORS]
        /// Включает цвета для индикаторов атаки, заклинаний AoE и радиуса обзора
        /// </summary>
        private void InitializeCustomIndicatorColours(WfePresetConfig cfg)
        {
            var indicators = cfg.CustomIndicatorColours;
            
            Rows.Add(new WfeOption { ParentGroup = "CustomIndicatorColours", Key = "CustomIndicatorColours.ColourEnabled", Value = indicators.ColourEnabled });
            Rows.Add(new WfeOption { ParentGroup = "CustomIndicatorColours", Key = "CustomIndicatorColours.Attack", Value = indicators.Attack });
            Rows.Add(new WfeOption { ParentGroup = "CustomIndicatorColours", Key = "CustomIndicatorColours.SpellAOE", Value = indicators.SpellAOE });
            Rows.Add(new WfeOption { ParentGroup = "CustomIndicatorColours", Key = "CustomIndicatorColours.SightRadius", Value = indicators.SightRadius });
        }

        /// <summary>
        /// Инициализация настроек отображения урона [DAMAGEDRAW]
        /// Включает настройки цветов, позиций и анимации отображения урона
        /// </summary>
        private void InitializeDamageDraw(WfePresetConfig cfg)
        {
            var damageDraw = cfg.DamageDraw;
            
            // Основные настройки
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.Enabled", Value = damageDraw.Enabled });
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.HeroOnly", Value = damageDraw.HeroOnly });
            
            // Цвета урона
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.PhysicalColour", Value = damageDraw.PhysicalColour });
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.MagicalColour", Value = damageDraw.MagicalColour });
            
            // Параметры отображения
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.PhysicalOffset", Value = damageDraw.PhysicalOffset });
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.MagicalOffset", Value = damageDraw.MagicalOffset });
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.Height", Value = damageDraw.Height });
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.Angle", Value = damageDraw.Angle });
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.Speed", Value = damageDraw.Speed });
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.Size", Value = damageDraw.Size });
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.DurationSec", Value = damageDraw.DurationSec });
            
            // Настройки видимости для разных типов юнитов
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.ShowForAlly", Value = damageDraw.ShowForAlly });
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.ShowForEnemy", Value = damageDraw.ShowForEnemy });
            Rows.Add(new WfeOption { ParentGroup = "DamageDraw", Key = "DamageDraw.ShowForMy", Value = damageDraw.ShowForMy });
        }

        /// <summary>
        /// Инициализация настроек горячих клавиш [HOTKEYS]
        /// Включает все системные горячие клавиши: утилиты, камера, юниты, рисовалки
        /// </summary>
        private void InitializeHotKeys(WfePresetConfig cfg)
        {
            var hotkeys = cfg.HotKeys;
            
            // Утилиты
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.UpdateData", Value = hotkeys.UpdateData });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.WindowBorderless", Value = hotkeys.WindowBorderless });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.MouseLock", Value = hotkeys.MouseLock });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.WideScreen", Value = hotkeys.WideScreen });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.Pause", Value = hotkeys.Pause });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.HideUI", Value = hotkeys.HideUI });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.ToggleMultiboardState", Value = hotkeys.ToggleMultiboardState });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.ShowHideMultiboard", Value = hotkeys.ShowHideMultiboard });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.ClearMessages", Value = hotkeys.ClearMessages });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.ClearChat", Value = hotkeys.ClearChat });
            
            // Камера
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.Override", Value = hotkeys.Override });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.Restore", Value = hotkeys.Restore });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.Distance", Value = hotkeys.Distance });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.Height", Value = hotkeys.Height });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.Incline", Value = hotkeys.Incline });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.Rotation", Value = hotkeys.Rotation });
            
            // Юниты
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.Save", Value = hotkeys.Save });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.Select", Value = hotkeys.Select });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.Autoselect", Value = hotkeys.Autoselect });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.ClearSelection", Value = hotkeys.ClearSelection });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.MoveCamera", Value = hotkeys.MoveCamera });
            
            // Дополнительные функции (каст)
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.SelfCast", Value = hotkeys.SelfCast });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.AutoCastKey", Value = hotkeys.AutoCastKey });
            
            // Рисовалки (индикаторы дальности)
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.DrawAttackOnHover", Value = hotkeys.DrawAttackOnHover });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.DrawAttack", Value = hotkeys.DrawAttack });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.DrawSpellAoeOnHover", Value = hotkeys.DrawSpellAoeOnHover });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.DrawSpellAoe", Value = hotkeys.DrawSpellAoe });
            Rows.Add(new WfeOption { ParentGroup = "HotKeys", Key = "HotKeys.DrawSightRadius", Value = hotkeys.DrawSightRadius });
        }

        /// <summary>
        /// Инициализация привязок героев [HEROBINDS]
        /// Включает настройки быстрого выбора героев и движения камеры к ним
        /// </summary>
        private void InitializeHeroBinds(WfePresetConfig cfg)
        {
            var heroBinds = cfg.HeroBinds;
            
            // Основные настройки
            Rows.Add(new WfeOption { ParentGroup = "HeroBinds", Key = "HeroBinds.Enable", Value = heroBinds.Enable });
            Rows.Add(new WfeOption { ParentGroup = "HeroBinds", Key = "HeroBinds.CameraMoveTimeoutMs", Value = heroBinds.CameraMoveTimeoutMs });
            Rows.Add(new WfeOption { ParentGroup = "HeroBinds", Key = "HeroBinds.CameraMoveControl", Value = heroBinds.CameraMoveControl });
            
            // Слоты героев (7 слотов)
            InitializeHeroBindSlot("HeroBinds", "Slot1", heroBinds.Slot1);
            InitializeHeroBindSlot("HeroBinds", "Slot2", heroBinds.Slot2);
            InitializeHeroBindSlot("HeroBinds", "Slot3", heroBinds.Slot3);
            InitializeHeroBindSlot("HeroBinds", "Slot4", heroBinds.Slot4);
            InitializeHeroBindSlot("HeroBinds", "Slot5", heroBinds.Slot5);
            InitializeHeroBindSlot("HeroBinds", "Slot6", heroBinds.Slot6);
            InitializeHeroBindSlot("HeroBinds", "Slot7", heroBinds.Slot7);
        }

        /// <summary>
        /// Вспомогательный метод для инициализации слота привязки героя
        /// </summary>
        /// <param name="parentGroup">Родительская группа (HeroBinds)</param>
        /// <param name="slotName">Имя слота (Slot1, Slot2, и т.д.)</param>
        /// <param name="slot">Объект слота с настройками</param>
        private void InitializeHeroBindSlot(string parentGroup, string slotName, HeroBindCell slot)
        {
            Rows.Add(new WfeOption { ParentGroup = parentGroup, ChildGroup = slotName, Key = $"{parentGroup}.{slotName}.Key", Value = slot.Key });
            Rows.Add(new WfeOption { ParentGroup = parentGroup, ChildGroup = slotName, Key = $"{parentGroup}.{slotName}.MoveCamera", Value = slot.MoveCamera });
        }

        /// <summary>
        /// Инициализация привязок способностей [KEYBINDS] + [SMARTCAST]
        /// Включает привязки клавиш для способностей в сетке 4x3 (A_X{0..3}Y{0..2})
        /// </summary>
        private void InitializeAbilityBinds(WfePresetConfig cfg)
        {
            var abilityBinds = cfg.AbilityBinds;
            
            // Инициализация всех ячеек способностей A_X{0..3}Y{0..2}
            // Строка 0 (верхняя)
            InitializeAbilityBindCell("AbilityBinds", "A_X0Y0", abilityBinds.A_X0Y0);
            InitializeAbilityBindCell("AbilityBinds", "A_X1Y0", abilityBinds.A_X1Y0);
            InitializeAbilityBindCell("AbilityBinds", "A_X2Y0", abilityBinds.A_X2Y0);
            InitializeAbilityBindCell("AbilityBinds", "A_X3Y0", abilityBinds.A_X3Y0);
            
            // Строка 1 (средняя)
            InitializeAbilityBindCell("AbilityBinds", "A_X0Y1", abilityBinds.A_X0Y1);
            InitializeAbilityBindCell("AbilityBinds", "A_X1Y1", abilityBinds.A_X1Y1);
            InitializeAbilityBindCell("AbilityBinds", "A_X2Y1", abilityBinds.A_X2Y1);
            InitializeAbilityBindCell("AbilityBinds", "A_X3Y1", abilityBinds.A_X3Y1);
            
            // Строка 2 (нижняя)
            InitializeAbilityBindCell("AbilityBinds", "A_X0Y2", abilityBinds.A_X0Y2);
            InitializeAbilityBindCell("AbilityBinds", "A_X1Y2", abilityBinds.A_X1Y2);
            InitializeAbilityBindCell("AbilityBinds", "A_X2Y2", abilityBinds.A_X2Y2);
            InitializeAbilityBindCell("AbilityBinds", "A_X3Y2", abilityBinds.A_X3Y2);
        }

        /// <summary>
        /// Вспомогательный метод для инициализации ячейки привязки способности
        /// </summary>
        /// <param name="parentGroup">Родительская группа (AbilityBinds)</param>
        /// <param name="cellName">Имя ячейки (A_X0Y0, A_X1Y0, и т.д.)</param>
        /// <param name="cell">Объект ячейки с настройками клавиши и смарткаста</param>
        private void InitializeAbilityBindCell(string parentGroup, string cellName, KeySmartcastCell cell)
        {
            Rows.Add(new WfeOption { ParentGroup = parentGroup, ChildGroup = cellName, Key = $"{parentGroup}.{cellName}.Key", Value = cell?.Key ?? "" });
            Rows.Add(new WfeOption { ParentGroup = parentGroup, ChildGroup = cellName, Key = $"{parentGroup}.{cellName}.Smartcast", Value = cell?.Smartcast ?? false });
        }

        /// <summary>
        /// Инициализация привязок предметов [KEYBINDS] + [SMARTCAST] (Items: I_*)
        /// Включает привязки клавиш для предметов в сетке 2x3 (I_X{0..1}Y{0..2})
        /// </summary>
        private void InitializeItemBinds(WfePresetConfig cfg)
        {
            var itemBinds = cfg.ItemBinds;
            
            // Инициализация всех ячеек предметов I_X{0..1}Y{0..2}
            // Строка 0 (верхняя)
            InitializeItemBindCell("ItemBinds", "I_X0Y0", itemBinds.I_X0Y0);
            InitializeItemBindCell("ItemBinds", "I_X1Y0", itemBinds.I_X1Y0);
            
            // Строка 1 (средняя)
            InitializeItemBindCell("ItemBinds", "I_X0Y1", itemBinds.I_X0Y1);
            InitializeItemBindCell("ItemBinds", "I_X1Y1", itemBinds.I_X1Y1);
            
            // Строка 2 (нижняя)
            InitializeItemBindCell("ItemBinds", "I_X0Y2", itemBinds.I_X0Y2);
            InitializeItemBindCell("ItemBinds", "I_X1Y2", itemBinds.I_X1Y2);
        }

        /// <summary>
        /// Вспомогательный метод для инициализации ячейки привязки предмета
        /// </summary>
        /// <param name="parentGroup">Родительская группа (ItemBinds)</param>
        /// <param name="cellName">Имя ячейки (I_X0Y0, I_X1Y0, и т.д.)</param>
        /// <param name="cell">Объект ячейки с настройками клавиши и смарткаста</param>
        private void InitializeItemBindCell(string parentGroup, string cellName, KeySmartcastCell cell)
        {
            Rows.Add(new WfeOption { ParentGroup = parentGroup, ChildGroup = cellName, Key = $"{parentGroup}.{cellName}.Key", Value = cell?.Key ?? "" });
            Rows.Add(new WfeOption { ParentGroup = parentGroup, ChildGroup = cellName, Key = $"{parentGroup}.{cellName}.Smartcast", Value = cell?.Smartcast ?? false });
        }

        /// <summary>
        /// Инициализация привязок книги заклинаний [KEYBINDS] + [SMARTCAST] (Spellbook: SA_*)
        /// Включает привязки клавиш для изучения способностей в сетке 4x3 (SA_X{0..3}Y{0..2})
        /// </summary>
        private void InitializeSpellbookBinds(WfePresetConfig cfg)
        {
            var spellbookBinds = cfg.SpellbookBinds;
            
            // Инициализация всех ячеек книги заклинаний SA_X{0..3}Y{0..2}
            // Строка 0 (верхняя)
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X0Y0", spellbookBinds.SA_X0Y0);
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X1Y0", spellbookBinds.SA_X1Y0);
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X2Y0", spellbookBinds.SA_X2Y0);
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X3Y0", spellbookBinds.SA_X3Y0);
            
            // Строка 1 (средняя)
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X0Y1", spellbookBinds.SA_X0Y1);
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X1Y1", spellbookBinds.SA_X1Y1);
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X2Y1", spellbookBinds.SA_X2Y1);
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X3Y1", spellbookBinds.SA_X3Y1);
            
            // Строка 2 (нижняя)
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X0Y2", spellbookBinds.SA_X0Y2);
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X1Y2", spellbookBinds.SA_X1Y2);
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X2Y2", spellbookBinds.SA_X2Y2);
            InitializeSpellbookBindCell("SpellbookBinds", "SA_X3Y2", spellbookBinds.SA_X3Y2);
        }

        /// <summary>
        /// Вспомогательный метод для инициализации ячейки привязки книги заклинаний
        /// </summary>
        /// <param name="parentGroup">Родительская группа (SpellbookBinds)</param>
        /// <param name="cellName">Имя ячейки (SA_X0Y0, SA_X1Y0, и т.д.)</param>
        /// <param name="cell">Объект ячейки с настройками клавиши и смарткаста</param>
        private void InitializeSpellbookBindCell(string parentGroup, string cellName, KeySmartcastCell cell)
        {
            Rows.Add(new WfeOption { ParentGroup = parentGroup, ChildGroup = cellName, Key = $"{parentGroup}.{cellName}.Key", Value = cell?.Key ?? "" });
            Rows.Add(new WfeOption { ParentGroup = parentGroup, ChildGroup = cellName, Key = $"{parentGroup}.{cellName}.Smartcast", Value = cell?.Smartcast ?? false });
        }

        /// <summary>
        /// Инициализация привязок нейтрального магазина [KEYBINDS] + [SMARTCAST] (Neutral Shop: NS_*)
        /// Включает привязки клавиш для покупки предметов в нейтральном магазине в сетке 4x3 (NS_X{0..3}Y{0..2})
        /// </summary>
        private void InitializeNeutralShopBinds(WfePresetConfig cfg)
        {
            var neutralShopBinds = cfg.NeutralShopBinds;
            
            // Инициализация всех ячеек нейтрального магазина NS_X{0..3}Y{0..2}
            // Строка 0 (верхняя)
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X0Y0", neutralShopBinds.NS_X0Y0);
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X1Y0", neutralShopBinds.NS_X1Y0);
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X2Y0", neutralShopBinds.NS_X2Y0);
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X3Y0", neutralShopBinds.NS_X3Y0);
            
            // Строка 1 (средняя)
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X0Y1", neutralShopBinds.NS_X0Y1);
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X1Y1", neutralShopBinds.NS_X1Y1);
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X2Y1", neutralShopBinds.NS_X2Y1);
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X3Y1", neutralShopBinds.NS_X3Y1);
            
            // Строка 2 (нижняя)
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X0Y2", neutralShopBinds.NS_X0Y2);
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X1Y2", neutralShopBinds.NS_X1Y2);
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X2Y2", neutralShopBinds.NS_X2Y2);
            InitializeNeutralShopBindCell("NeutralShopBinds", "NS_X3Y2", neutralShopBinds.NS_X3Y2);
        }

        /// <summary>
        /// Вспомогательный метод для инициализации ячейки привязки нейтрального магазина
        /// </summary>
        /// <param name="parentGroup">Родительская группа (NeutralShopBinds)</param>
        /// <param name="cellName">Имя ячейки (NS_X0Y0, NS_X1Y0, и т.д.)</param>
        /// <param name="cell">Объект ячейки с настройками клавиши и смарткаста</param>
        private void InitializeNeutralShopBindCell(string parentGroup, string cellName, KeySmartcastCell cell)
        {
            Rows.Add(new WfeOption { ParentGroup = parentGroup, ChildGroup = cellName, Key = $"{parentGroup}.{cellName}.Key", Value = cell?.Key ?? "" });
            Rows.Add(new WfeOption { ParentGroup = parentGroup, ChildGroup = cellName, Key = $"{parentGroup}.{cellName}.Smartcast", Value = cell?.Smartcast ?? false });
        }

        /// <summary>
        /// Инициализация настроек камеры [CAMERA]
        /// Включает настройки модификации камеры и шагов изменения параметров
        /// </summary>
        private void InitializeCameraSteps(WfePresetConfig cfg)
        {
            var cameraSteps = cfg.CameraSteps;
            
            // Основная настройка возможности модификации камеры
            Rows.Add(new WfeOption { ParentGroup = "CameraSteps", Key = "CameraSteps.CameraModifiable", Value = cameraSteps.CameraModifiable });
            
            // Шаги изменения параметров камеры
            Rows.Add(new WfeOption { ParentGroup = "CameraSteps", Key = "CameraSteps.Distance", Value = cameraSteps.Distance });
            Rows.Add(new WfeOption { ParentGroup = "CameraSteps", Key = "CameraSteps.Height", Value = cameraSteps.Height });
            Rows.Add(new WfeOption { ParentGroup = "CameraSteps", Key = "CameraSteps.Rotation", Value = cameraSteps.Rotation });
            Rows.Add(new WfeOption { ParentGroup = "CameraSteps", Key = "CameraSteps.Incline", Value = cameraSteps.Incline });
            
            // Настройки дальности отображения
            Rows.Add(new WfeOption { ParentGroup = "CameraSteps", Key = "CameraSteps.FarZ", Value = cameraSteps.FarZ });
            Rows.Add(new WfeOption { ParentGroup = "CameraSteps", Key = "CameraSteps.FogZ", Value = cameraSteps.FogZ });
        }

        /// <summary>
        /// Инициализация настроек задержек [DELAY]
        /// Включает задержки для старта игры, LAN, Battle.net и повторного клика правой кнопкой
        /// </summary>
        private void InitializeDelay(WfePresetConfig cfg)
        {
            var delay = cfg.Delay;
            
            // Основная настройка включения задержек
            Rows.Add(new WfeOption { ParentGroup = "Delay", Key = "Delay.Enabled", Value = delay.Enabled });
            
            // Задержки для разных типов подключений
            Rows.Add(new WfeOption { ParentGroup = "Delay", Key = "Delay.GameStart", Value = delay.GameStart });
            Rows.Add(new WfeOption { ParentGroup = "Delay", Key = "Delay.LAN", Value = delay.LAN });
            Rows.Add(new WfeOption { ParentGroup = "Delay", Key = "Delay.BattleNet", Value = delay.BattleNet });
            
            // Задержка повторного клика правой кнопкой мыши
            Rows.Add(new WfeOption { ParentGroup = "Delay", Key = "Delay.RepeatRightMouseClickDelayMs", Value = delay.RepeatRightMouseClickDelayMs });
        }

        /// <summary>
        /// Инициализация настроек интерфейса [INTERFACE]
        /// Включает основные настройки модификации UI и вложенные компоненты
        /// </summary>
        private void InitializeCustomInterface(WfePresetConfig cfg)
        {
            var customInterface = cfg.CustomInterface;
            
            // Основная настройка включения модификации интерфейса
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", Key = "CustomInterface.EnableUIModification", Value = customInterface.EnableUIModification });
            
            // Настройки улучшенного интерфейса UpgradedUi
            if (customInterface.UpgradedUi != null)
            {
                InitializeUpgradedUi(customInterface.UpgradedUi);
            }
            
            // Настройки интерфейса баффов BuffUI
            InitializeBuffUi(customInterface.BuffUI);
            
            // Настройки интерфейса кулдаунов CooldownUI
            InitializeCooldownUi(customInterface.CooldownUI);
        }

        /// <summary>
        /// Инициализация настроек улучшенного интерфейса [UPGRADEDUI]
        /// Включает настройки аспектного соотношения и видимости элементов UI
        /// </summary>
        private void InitializeUpgradedUi(UpgradedUi upgradedUi)
        {
            // Основные настройки
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.Enable", Value = upgradedUi.Enable });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.AutoDetectAspectRatio", Value = upgradedUi.AutoDetectAspectRatio });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.AspectRatioId", Value = upgradedUi.AspectRatioId });
            
            // Курсор и экран
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.SlimCursor", Value = upgradedUi.SlimCursor });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.BlackBars", Value = upgradedUi.BlackBars });
            
            // Элементы интерфейса
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.Console", Value = upgradedUi.Console });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.UpperMenuBar", Value = upgradedUi.UpperMenuBar });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.AbilityButtons", Value = upgradedUi.AbilityButtons });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.ItemButtons", Value = upgradedUi.ItemButtons });
            
            // Информационные панели
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.Leaderboard", Value = upgradedUi.Leaderboard });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.Minimap", Value = upgradedUi.Minimap });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.Portrait", Value = upgradedUi.Portrait });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.PeonIcon", Value = upgradedUi.PeonIcon });
            
            // Подсказки и дополнительная информация
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.Tooltip", Value = upgradedUi.Tooltip });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.HeroOverheadTip", Value = upgradedUi.HeroOverheadTip });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.InfoBar", Value = upgradedUi.InfoBar });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.ResourceBar", Value = upgradedUi.ResourceBar });
            
            // Иконки и кнопки героев
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.HeroIcons", Value = upgradedUi.HeroIcons });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.AllyAbilityButtons", Value = upgradedUi.AllyAbilityButtons });
            
            // Панели воспроизведения и дополнительные элементы
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.ReplayPanel", Value = upgradedUi.ReplayPanel });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.MinimapButtons", Value = upgradedUi.MinimapButtons });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.InventoryCover", Value = upgradedUi.InventoryCover });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "UpgradedUi", Key = "CustomInterface.UpgradedUi.TimeIndicator", Value = upgradedUi.TimeIndicator });
        }

        /// <summary>
        /// Инициализация настроек интерфейса баффов [BUFFUI]
        /// Включает настройки отображения баффов, их длительности и анимации
        /// </summary>
        private void InitializeBuffUi(BuffUi buffUi)
        {
            // Основные настройки баффов
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "BuffUI", Key = "CustomInterface.BuffUI.Enable", Value = buffUi.Enable });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "BuffUI", Key = "CustomInterface.BuffUI.UpgradedBuffBar", Value = buffUi.UpgradedBuffBar });
            
            // Настройки отображения длительности
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "BuffUI", Key = "CustomInterface.BuffUI.DrawBuffDuration", Value = buffUi.DrawBuffDuration });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "BuffUI", Key = "CustomInterface.BuffUI.DrawAuraDuration", Value = buffUi.DrawAuraDuration });
            
            // Индикаторы и анимация
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "BuffUI", Key = "CustomInterface.BuffUI.ShowIndicator", Value = buffUi.ShowIndicator });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "BuffUI", Key = "CustomInterface.BuffUI.EnableFade", Value = buffUi.EnableFade });
            
            // Технические параметры
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "BuffUI", Key = "CustomInterface.BuffUI.RefreshTimeMs", Value = buffUi.RefreshTimeMs });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "BuffUI", Key = "CustomInterface.BuffUI.TextSize", Value = buffUi.TextSize });
        }

        /// <summary>
        /// Инициализация настроек интерфейса кулдаунов [COOLDOWNUI]
        /// Включает настройки отображения времени перезарядки способностей и их визуализацию
        /// </summary>
        private void InitializeCooldownUi(CooldownUi cooldownUi)
        {
            // Основные настройки кулдаунов
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "CooldownUI", Key = "CustomInterface.CooldownUI.Enable", Value = cooldownUi.Enable });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "CooldownUI", Key = "CustomInterface.CooldownUI.ShowIndicator", Value = cooldownUi.ShowIndicator });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "CooldownUI", Key = "CustomInterface.CooldownUI.OverrideIndicator", Value = cooldownUi.OverrideIndicator });
            
            // Настройки отображения времени
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "CooldownUI", Key = "CustomInterface.CooldownUI.DisplayMinutes", Value = cooldownUi.DisplayMinutes });
            
            // Технические параметры
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "CooldownUI", Key = "CustomInterface.CooldownUI.RefreshTimeMs", Value = cooldownUi.RefreshTimeMs });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "CooldownUI", Key = "CustomInterface.CooldownUI.TextSize", Value = cooldownUi.TextSize });
            
            // Цвета текста
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "CooldownUI", Key = "CustomInterface.CooldownUI.TextColour", Value = cooldownUi.TextColour });
            Rows.Add(new WfeOption { ParentGroup = "CustomInterface", ChildGroup = "CooldownUI", Key = "CustomInterface.CooldownUI.Shadow", Value = cooldownUi.Shadow });
        }
    }
}
