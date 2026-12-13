using LabApi.Features.Wrappers;
using TextChat.API.Enums;

namespace TextChat.API.EventArgs
{
    public class SentMessageEventArgs : IEventArgs
    {
        public SentMessageEventArgs(Player player, string text, MessageType type)
        {
            Player = player;
            Text = text;
            Type = type;
        }

        public Player Player { get; }

        public string Text { get; set; }

        public MessageType Type { get; }
    }
}