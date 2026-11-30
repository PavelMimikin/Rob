using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.BecomeRobber;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.LootObjectModel;
using Models.Prediction.BattleInput;
using Models.References.Input;
using Models.References.LootObject;
using UnityEngine.Localization;

namespace Game.Battle.Entities.LocationLootables
{
	public class LocationLootObjectTargetActions
	{
		[CompilerGenerated]
		private readonly TargetAction _003CTakeAction_003Ek__BackingField;

		private readonly int _entityId;

		private readonly BattleInputModel _battleInputModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly NotificationError _notificationError;

		private readonly ILootObjectModel _lootObjectModel;

		private readonly LootObjectItemDescription _lootObjectItemDescription;

		private readonly UseEntityCommandDescription _useEntityCommandDescription;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly bool _suggestsBecomingRobber;

		public TargetAction TakeAction
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeAction_003Ek__BackingField;
			}
		}

		public LocationLootObjectTargetActions(ILootObjectModel lootObjectModel, int entityId, BattleScreenContent battleScreenContent, BattleModel battleModel, PersonalNotificationModel personalNotificationModel, LootObjectItemDescription lootObjectItemDescription, UseEntityCommandDescription useEntityCommandDescription, GlobalUISoundModel uiSoundModel)
		{
		}

		private void OnTakeAction()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
