using System.Collections.Generic;
using IrinaBot.WfeService.Attributes;

namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Конфигурация быстрых сообщений [QUICKCHAT]
    /// </summary>
    public sealed class QuickChat
    {
        [Ini("QUICKCHAT", "SENDTOALL")] 
        public bool SendToAll { get; set; } = false;

        /// <summary>
        /// Список элементов быстрого чата (ключ + сообщение)
        /// </summary>
        public List<QuickChatItem> Items { get; set; } = new();
    }
}
