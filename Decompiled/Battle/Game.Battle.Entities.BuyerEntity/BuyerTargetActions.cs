using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.Entities.BuyerEntity;

public class BuyerTargetActions
{
	private readonly GlobalModel _globalModel;

	private readonly BattleModel _battleModel;

	private readonly BuyerPrivateEntityModel _buyerEntityModel;

	public TargetAction Action { get; }

	public BuyerTargetActions(GlobalModel globalModel, BattleModel battleModel, BuyerPrivateEntityModel buyerEntityModel, BattleScreenContent battleScreenContent)
	{
	}

	private void TriggerAction()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
