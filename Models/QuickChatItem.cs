namespace IrinaBot.WfeService.Models
{
    /// <summary>
    /// Элемент быстрого чата (ключ + сообщение)
    /// </summary>
    public sealed class QuickChatItem
    {
        public string Key { get; set; } = "";
        public string Message { get; set; } = "";

        public QuickChatItem() { }

        public QuickChatItem(string key, string message)
        {
            Key = key;
            Message = message;
        }
    }
}
