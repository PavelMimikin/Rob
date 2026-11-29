using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Ui;
using Game.Global;
using Game.Global.Codex;
using Game.UI;
using Inputs;
using Network.Connection;

namespace Game.Battle.Inputs;

public class PlayerCityInputStateUpdater : IInputHandler
{
	private readonly IBattleEntitiesModel _battleEntitiesModel;

	private readonly (InputMask, IUpdater)[] _inCar;

	private readonly (InputMask, IUpdater)[] _inHelicopter;

	private readonly (InputMask, IUpdater)[] _inHiddenObject;

	private readonly (InputMask, IUpdater)[] _idle;

	private readonly (InputMask, IUpdater)[] _idleKnockout;

	private readonly (InputMask, IUpdater)[] _idleArrested;

	private readonly (InputMask, IUpdater)[] _idleSurrender;

	public (InputMask, IUpdater)[] Handlers => null;

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	private (InputMask, IUpdater)[] GetHandler(IUpdater mainAction, IUpdater mainLook, IUpdater movement, IUpdater back, IUpdater interact, IUpdater notification, IUpdater voiceChat)
	{
		return null;
	}

	public PlayerCityInputStateUpdater(BattleModel battleModel, InputActions.BattleActions actions, InputActions.CharacterControlActions characterActions, IBattleUiView battleUiView, DeviceId deviceId, GlobalModel globalModel, BattleScreenContent battleScreenContent, ClickableItemsModel<CodexBuffsDescription> buffsClickableItemsModel, IRoomConnection battleRoomConnection, UpdaterPool updaterPool, IRegisterDisposable disposable)
	{
	}
}
