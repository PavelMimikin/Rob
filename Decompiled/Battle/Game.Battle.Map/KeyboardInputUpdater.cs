using Core.Updater;
using Game.Global;
using Game.Global.ContextActions;
using Game.Global.UI;
using Game.Global.UI.Map;
using Game.Shared.Models;
using Inputs;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Map;

internal class KeyboardInputUpdater : IInputHandler
{
	private readonly MapDialogModel _mapDialogModel;

	private readonly BattleUISoundModel _uiSoundModel;

	private readonly Vector2 _centerOffset;

	private readonly GeneralContextActionRules _contextActionRules;

	private readonly RealmBattleStateModel _realmBattleStateModel;

	private readonly RealmInfoModel _realmInfoModel;

	private readonly GlobalUISoundModel _globalUISoundModel;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public KeyboardInputUpdater(GlobalModel globalModel, BattleModel battleModel, InputActions inputActions, MapDialogView mapDialogView, IRoomConnection roomConnectionsBattle, PointerButtonsItemModel openTooltipButtonsModel, PointerButtonsCargoModel pointerButtonsCargoModel, BattleScreenContent battleScreenContent, MapModel mapModel, MapSizeModel mapSizeModel, GeneralContextActionRules contextActionRules)
	{
	}

	private void ReportSettlementName()
	{
	}

	private void OnClickObjectivesPanelToggleVisibility()
	{
	}

	private void BackMap()
	{
	}

	private void CloseMap()
	{
	}

	private void CloseMapObjectInfoPanel()
	{
	}
}
