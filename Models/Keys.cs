using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IrinaBot.WfeService.Bindings;

namespace IrinaBot.WfeService.Models
{
    public sealed class Keys
    {
        public AbilityBinds AbilityBinds { get; set; } = new();
        public ItemBinds ItemBinds { get; set; } = new();
        public SpellbookBinds SpellbookBinds { get; set; } = new();
        public NeutralShopBinds NeutralShopBinds { get; set; } = new();
        public HeroBinds HeroBinds { get; set; } = new();
    }
}
