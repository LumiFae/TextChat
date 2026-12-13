using System.Text.RegularExpressions;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Features.Console;
using LabApi.Features.Extensions;
using LabApi.Features.Wrappers;
using TextChat.API.Enums;
using TextChat.API.EventArgs;
using TextChat.API.Features;

namespace TextChat
{
    public static class Events
    {
        private static Config Config => Plugin.Instance.Config;
        
        private static Translation Translation => Plugin.Instance.Translation;

        /// <summary>
        /// Invoked before a message is sent.
        /// </summary>
        public static event Action<SendingMessageEventArgs> SendingMessage;

        /// <summary>
        /// Invoked when a message is invalid by it containing a banned word.
        /// </summary>
        public static event Action<SendingInvalidMessageEventArgs> SendingInvalidMessage;

        /// <summary>
        /// Invoked whenever a message is sent.
        /// </summary>
        public static event Action<SentMessageEventArgs> SentMessage;

        /// <summary>
        /// Invoked before a current message hint is sent to the player, allows for overwriting the hint sending method.
        /// </summary>
        public static event Action<SendingProximityHintEventArgs> SendingProximityHint;

        /// <summary>
        /// Invoked before sending a message not controlled by this plugin.
        /// </summary>
        public static event Action<SendingOtherMessageEventArgs> SendingOtherMessage;

        public static event Action<SelectingMessageTypeEventArgs> SelectingMessageType;

        public static string TrySendMessage(Player player, string text)
        {
            SendingMessageEventArgs sendingMsgEventArgs = OnSendingMessage(player, text);

            if (sendingMsgEventArgs.Response != null)
                return sendingMsgEventArgs.Response;

            text = sendingMsgEventArgs.Text.Trim();

            if (!MessageChecker.IsTextAllowed(text))
            {
                SendingInvalidMessage?.Invoke(new(player, text));
                return string.Format(Translation.ContainsBadWord, text);
            }

            // prevents people from putting their own styles into the text
            text = MessageChecker.NoParse(text);

            MessageType type = MessageType.Other;
            
            if (player.IsAlive && !player.IsSCP)
                type = MessageType.Proximity;

            if (!player.IsAlive || player.IsSCP)
                type = MessageType.UI;

            if (SelectingMessageType != null)
            {
                SelectingMessageTypeEventArgs ev = new(player, text, type);
                SelectingMessageType.Invoke(ev);
                type = ev.Type;
            }

            // ReSharper disable once ConvertIfStatementToSwitchStatement
            if (type == MessageType.Other && SendingOtherMessage == null)
                return Translation.NotValidRole;

            if (type == MessageType.Proximity)
            {
                if (text.Length > Plugin.Instance.Config.MaxMessageLength)
                    return Translation.ContentTooLong;
                
                Component.TrySpawn(player, text);
                SentMessage?.Invoke(new(player, text, type));
                return null;
            }

            if (type == MessageType.UI)
            {
                if (text.Length > Plugin.Instance.Config.MaxUserInterfaceMessageLength)
                    return Translation.ContentTooLong;

                try
                {
                    DisplayManager.AddText(player, text);
                }
                catch (UIException ex)
                {
                    return ex.Message;
                }

                SentMessage?.Invoke(new(player, text, type));
                return null;
            }

            Logger.Debug($"{player} is sending a other chat message.", Config.Debug);
            
            SendingOtherMessageEventArgs sendingOtherMessageEventArgs = OnSendingOtherMessage(player, text);

            if (sendingOtherMessageEventArgs.Response != null)
                return sendingOtherMessageEventArgs.Response;

            SentMessage?.Invoke(new(player, text, type));

            return null;
        }

        public static SendingMessageEventArgs OnSendingMessage(Player player, string text)
        {
            SendingMessageEventArgs ev = new(player, text);
            SendingMessage?.Invoke(ev);
            return ev;
        }

        public static SendingOtherMessageEventArgs OnSendingOtherMessage(Player player, string text)
        {
            SendingOtherMessageEventArgs ev = new(player, text);
            SendingOtherMessage?.Invoke(ev);
            return ev;
        }

        public static SendingProximityHintEventArgs OnSendingProximityHint(Player player, string text, string hintContent)
        {
            SendingProximityHintEventArgs ev = new(player, text, hintContent);
            SendingProximityHint?.Invoke(ev);
            return ev;
        }

        public static void OnChangedRole(PlayerChangedRoleEventArgs ev)
        {
            if (ev.NewRole.RoleTypeId.IsDead())
                DisplayManager.Canvas.Show(ev.Player.ReferenceHub);
            else
                DisplayManager.Canvas.Hide(ev.Player.ReferenceHub);
        }

        public static void OnRestarted()
        {
            DisplayManager.Canvas.Destroy();
        }

        public static void OnWaitingForPlayers()
        {
            DisplayManager.CreateCanvas();
        }
    }
}