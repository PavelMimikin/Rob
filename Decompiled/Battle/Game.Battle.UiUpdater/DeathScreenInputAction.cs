using Core.Updater;
using Game.Battle.DeathDialog;
using Game.Global;
using Game.Global.ContextActions;
using Game.Shared;
using Game.Shared.Models;
using Inputs;
using Network.Connections;

namespace Game.Battle.UiUpdater;

public class DeathScreenInputAction : IInputHandler
{
	private readonly DeathScreenView _view;

	private readonly InputActions _inputActions;

	private readonly GeneralContextActionRules _generalContextActionRules;

	private readonly IRoomConnections _roomConnections;

	private readonly DeathScreenModel _dialogModel;

	private readonly GlobalUISoundModel _uiSoundModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public DeathScreenInputAction(DeathScreenView view, NetworkStatusModel networkStatusModel, BattleModel battleModel, GlobalModel globalModel, InputActions inputActions, GeneralContextActionRules generalContextActionRules, IRoomConnections roomConnections)
	{
	}

	private void OnRemoveFromBlackListButton()
	{
	}

	private void OnAddToBlackListButton()
	{
	}

	private void OnClickReportButton()
	{
	}

	private void OnClickContextButton()
	{
	}

	private void TryToCloseContextOnClickElsewhere()
	{
	}
}
