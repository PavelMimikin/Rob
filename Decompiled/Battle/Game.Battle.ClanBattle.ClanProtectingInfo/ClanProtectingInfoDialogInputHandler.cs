using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Common;
using Game.Global;
using Inputs;
using Network.Connections;

namespace Game.Battle.ClanBattle.ClanProtectingInfo;

public class ClanProtectingInfoDialogInputHandler : IInputHandler
{
	private readonly ClanProtectingInfoDialogModel _dialogModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public ClanProtectingInfoDialogInputHandler(ClanProtectingInfoDialogModel dialogModel, GlobalModel globalModel, InputActions inputActions, ClanProtectingInfoDialogView dialogView, IRoomConnections roomConnections, GlobalScreenContent globalScreenContent, PointerButtonDelayInputUpdater.TriggerMode scheduleTooltipTriggerMode, UpdaterPool updaterPool, IRegisterDisposable disposable)
	{
	}

	private void CloseDialog()
	{
	}
}
