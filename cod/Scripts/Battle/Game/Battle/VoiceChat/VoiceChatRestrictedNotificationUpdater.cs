using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Inputs;
using Game.Global;
using Game.Global.Chat;
using Game.Shared.Models;
using UI;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatRestrictedNotificationUpdater : IUpdater
	{
		private readonly InputModel _voiceChatInputModel;

		private readonly ChatRestrictionModel _chatRestrictionModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly Text<long> _restrictedText;

		private bool _isTriggered;

		public VoiceChatRestrictedNotificationUpdater(GlobalModel globalModel, BattleModel battleModel, NotificationKeys notificationKeys)
		{
		}

		public void Update()
		{
		}
	}
}
