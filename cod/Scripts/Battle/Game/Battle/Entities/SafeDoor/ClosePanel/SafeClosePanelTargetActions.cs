using System.Runtime.CompilerServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.SafeDoor.ClosePanel
{
	public class SafeClosePanelTargetActions
	{
		private readonly int _entityId;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		[CompilerGenerated]
		private readonly TargetAction _003CClose_003Ek__BackingField;

		public TargetAction Close
		{
			[CompilerGenerated]
			get
			{
				return _003CClose_003Ek__BackingField;
			}
		}

		public SafeClosePanelTargetActions(int entityId, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent)
		{
		}

		private void CloseSafe()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
