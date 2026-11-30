using Core.Updater;
using Framework.Core.Now;
using Game.Battle;
using Game.Battle.Ui;
using Game.Global.UI;

public class ForceKnockoutEndPanelViewUpdater : IUpdater
{
	private readonly GlobalInputHoldModel _holdModel;

	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly INow _now;

	private readonly ForceLeavePanelView _view;

	private readonly INow _serverNow;

	private bool _isKnockedOut;

	public ForceKnockoutEndPanelViewUpdater(GlobalInputHoldModel holdModel, IBattleEntitiesModel battleEntitiesModel, INow now, ForceLeavePanelView view, INow serverNow)
	{
	}

	public void Update()
	{
	}
}
