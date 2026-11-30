using System.Runtime.CompilerServices;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Game.Shared.Models;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Npc
{
	public class TraderTargetActions
	{
		private readonly BattleModel _battleModel;

		private readonly BattleNpcModel _npcModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly NpcView _npcView;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly TalkViewDescriptions _talkViewDescriptions;

		[CompilerGenerated]
		private readonly TargetAction _003CTradeAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CTalkAction_003Ek__BackingField;

		public TargetAction TradeAction
		{
			[CompilerGenerated]
			get
			{
				return _003CTradeAction_003Ek__BackingField;
			}
		}

		public TargetAction TalkAction
		{
			[CompilerGenerated]
			get
			{
				return _003CTalkAction_003Ek__BackingField;
			}
		}

		public TraderTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, BattleNpcModel npcModel, NpcView npcView)
		{
		}

		private void Trade()
		{
		}

		private void Talk()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
