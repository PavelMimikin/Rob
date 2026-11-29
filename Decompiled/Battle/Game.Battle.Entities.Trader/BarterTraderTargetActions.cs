using Core;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Notification;
using Models.References.Barter;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Trader;

public class BarterTraderTargetActions
{
	private readonly BattleModel _battleModel;

	private readonly GlobalModel _globalModel;

	private readonly LocationBarterTraderDescription _barterTraderDescription;

	private readonly BarterTraderView _view;

	private readonly TalkViewDescriptions _talkViewDescriptions;

	private readonly LocalizedString _targetName;

	private readonly ClientCodexModel _clientCodexModel;

	private bool _isDisposed;

	public TargetAction BarterAction { get; }

	public TargetAction TalkAction { get; }

	public BarterTraderTargetActions(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, LocationBarterTraderDescription barterTraderDescription, BarterTraderView view, IRegisterDisposable registerDisposable)
	{
	}

	private void Talk()
	{
	}

	private void Barter()
	{
	}

	private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
	{
	}
}
