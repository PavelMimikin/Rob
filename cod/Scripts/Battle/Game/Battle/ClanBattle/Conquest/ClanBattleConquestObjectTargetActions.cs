using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.References.ClanBattle;
using UnityEngine.Localization;

namespace Game.Battle.ClanBattle.Conquest
{
	public class ClanBattleConquestObjectTargetActions
	{
		private readonly BattleModel _battleModel;

		private readonly LocationClanBattleConquestObjectDescription _conquestObjectDescription;

		private readonly GlobalModel _globalModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		[CompilerGenerated]
		private readonly TargetAction _003COpen_003Ek__BackingField;

		public TargetAction Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public ClanBattleConquestObjectTargetActions(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, LocationClanBattleConquestObjectDescription conquestObjectDescription)
		{
		}

		private void OpenDialog()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
