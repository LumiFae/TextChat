using DisplayKit.Elements;
using LabApi.Features.Extensions.DisplayKit;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles.Subroutines;
using TextChat.API.Features;
using UnityEngine;
using UnityEngine.UIElements;
using Utils.NonAllocLINQ;
using Logger = LabApi.Features.Console.Logger;

namespace TextChat;

public static class DisplayManager
{
    public static DisplayCanvas Canvas;

    public static DisplayElement Element;

    private static List<DisplayText> ActiveText { get; } = [];

    private static Dictionary<Player, AbilityCooldown> Cooldowns { get; } = [];

    public static void CreateCanvas()
    {
        Canvas = DisplayCanvas.Create()
            .HideByDefault()
            .WithWidth(Length.Percent(100))
            .WithHeight(Length.Percent(100))
            .WithFontSize(Length.Pixels(22))
            .WithTextColor(Color.white);

        Element = Canvas
            .AddElement()
            .PositionAbsolute()
            .PlaceBottomLeft(Length.Percent(15), Length.Percent(17.5f))
            .WithMaxWidth(Length.Percent(30));
        
        Canvas.Spawn();
    }

    public static void AddText(Player player, string text)
    {
        if (Cooldowns.TryGetValue(player, out AbilityCooldown cooldown) && !cooldown.IsReady)
        {
            throw new UIException(Plugin.Instance.Translation.CooldownExceeded);
        }
        
        cooldown ??= new();
        Cooldowns.TryAdd(player, cooldown);
        cooldown.Trigger(Plugin.Instance.Config.MessageCooldown);
        
        string prefix = string.Format(Plugin.Instance.Translation.UserInterfacePrefix, player.DisplayName);
        text = prefix + text;
        
        DisplayText textElem = Element.AddText(text);
        ActiveText.Add(textElem);
        
        if(ActiveText.Count > Plugin.Instance.Config.MaxUserInterfaceMessages)
            ActiveText.LastOrDefault()?.TryRemove();
        
        Timing.CallDelayed(10, textElem.TryRemove);
    }

    private static void TryRemove(this DisplayText text)
    {
        ActiveText.Remove(text);
        if (text.Id == null)
            return;

        text.Content = string.Empty;
        text.Remove();
    }
}