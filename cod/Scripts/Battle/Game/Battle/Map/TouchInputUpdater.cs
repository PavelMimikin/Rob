using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Global;
using Game.Global.ContextActions;
using Game.Global.UI;
using Game.Global.UI.Map;
using Game.Shared.Models;
using Inputs;
using Network.Connection;

namespace Game.Battle.Map
{
	internal class TouchInputUpdater : IInputHandler
	{
		private readonly MapDialogModel _mapDialogModel;

		private readonly BattleUISoundModel _uiSoundModel;

		private readonly GeneralContextActionRules _contextActionRules;

		private readonly RealmBattleStateModel _realmBattleStateModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly GlobalUISoundModel _globalUISoundModel;

		private bool _isRequest;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public TouchInputUpdater(InputActions inputActions, TouchMapDialogView mapDialogView, IRoomConnection roomConnectionsBattle, PointerButtonsItemModel openTooltipButtonsModel, PointerButtonsCargoModel pointerButtonsCargoModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalModel globalModel, MapSizeModel mapSizeModel, MapModel mapModel, GeneralContextActionRules contextActionRules)
		{
		}

		private void ReportSettlementName()
		{
		}

		private void OnClickObjectivesPanelToggleVisibility()
		{
		}

		private void CloseMap()
		{
		}

		private void CloseMapObjectInfoPanel()
		{
		}
	}
}
