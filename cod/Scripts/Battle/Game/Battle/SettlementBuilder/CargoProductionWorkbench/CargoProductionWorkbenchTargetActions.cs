using System.Runtime.CompilerServices;
using Core.Pool;
using Framework.Core.Now;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.CargoProductionWorkbench;
using Models.Models.InteractRaycast;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	public class CargoProductionWorkbenchTargetActions
	{
		private readonly CargoProductionWorkbenchModel _model;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PersonalNotificationModel _notificationModel;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly CargoProductionWorkbenchViewDescriptions _viewDescriptions;

		private readonly InputActions.BattleActions _inputActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly INow _now;

		private readonly UpdaterPool _updaterPool;

		[CompilerGenerated]
		private readonly TargetAction _003CPutCargoAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CStopProcessAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CDrainReagentsAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003COpenBuilderAction_003Ek__BackingField;

		public TargetAction PutCargoAction
		{
			[CompilerGenerated]
			get
			{
				return _003CPutCargoAction_003Ek__BackingField;
			}
		}

		public TargetAction StopProcessAction
		{
			[CompilerGenerated]
			get
			{
				return _003CStopProcessAction_003Ek__BackingField;
			}
		}

		public TargetAction DrainReagentsAction
		{
			[CompilerGenerated]
			get
			{
				return _003CDrainReagentsAction_003Ek__BackingField;
			}
		}

		public TargetAction OpenBuilderAction
		{
			[CompilerGenerated]
			get
			{
				return _003COpenBuilderAction_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchTargetActions(CargoProductionWorkbenchModel model, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool)
		{
		}

		private void StartProcess()
		{
		}

		private void StopProcess()
		{
		}

		private void OpenBuilder()
		{
		}

		private void StopProcessInternal()
		{
		}

		private void Unavailable(LocalizedString notification, PersonalNotificationActionIds id)
		{
		}
	}
}
