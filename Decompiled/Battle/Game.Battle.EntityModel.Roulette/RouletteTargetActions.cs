using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Roulette;

public class RouletteTargetActions
{
	private readonly GlobalModel _globalModel;

	private readonly BattleModel _battleModel;

	private readonly RouletteEntityModel _entityModel;

	public TargetAction PlayAction { get; }

	public TargetAction ExchangeAction { get; }

	public RouletteTargetActions(GlobalModel globalModel, BattleModel battleModel, RouletteEntityModel entityModel, BattleScreenContent battleScreenContent)
	{
	}

	private void TriggerPlay()
	{
	}

	private void TriggerExchange()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
