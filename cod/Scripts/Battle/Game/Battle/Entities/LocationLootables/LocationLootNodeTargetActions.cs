using System.Runtime.CompilerServices;
using Game.Battle.BattleScreenContentModels;
using Game.Battle.BecomeRobber;
using Game.Battle.Entities.Building;
using Game.Battle.Target;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.LootNode;
using Models.Prediction.BattleInput;
using Models.References.LootNode;
using UnityEngine.Localization;

namespace Game.Battle.Entities.LocationLootables
{
	public class LocationLootNodeTargetActions
	{
		[CompilerGenerated]
		private readonly TargetAction _003CLootAction_003Ek__BackingField;

		private readonly NotificationError _notificationError;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly LootNodeModel _lootNode;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly int _lootNodeEntityId;

		private readonly LootNodeLootDescription _lootNodeLootDescription;

		private readonly BecomeRobberNotificationModel _becomeRobberNotificationModel;

		private readonly bool _suggestsBecomingRobber;

		public TargetAction LootAction
		{
			[CompilerGenerated]
			get
			{
				return _003CLootAction_003Ek__BackingField;
			}
		}

		public LocationLootNodeTargetActions(LootNodeModel lootNode, LootNodeViewDescriptions lootNodeViewDescriptions, NotificationError notificationError, PersonalNotificationModel personalNotificationModel, BattleModel battleModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent)
		{
		}

		private void OnLootAction()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
