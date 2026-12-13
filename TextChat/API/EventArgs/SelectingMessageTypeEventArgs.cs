using LabApi.Features.Wrappers;
using TextChat.API.Enums;

namespace TextChat.API.EventArgs;

public class SelectingMessageTypeEventArgs : IEventArgs
{
    public SelectingMessageTypeEventArgs(Player player, string text, MessageType type)
    {
        Player = player;
        Text = text;
        Type = type;
    }
    
    public Player Player { get; }
    public string Text { get; }
    public MessageType Type { get; set; }
}