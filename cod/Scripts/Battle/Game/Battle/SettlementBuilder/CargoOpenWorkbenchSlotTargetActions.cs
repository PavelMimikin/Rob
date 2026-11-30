using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Pool;
using Game.Battle.Entities.Player.ProlongedActions;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.CargoOpenWorkbenchSlot;
using Models.Models.InteractRaycast;
using Models.Prediction.BattleInput;
using Models.References.CargoOpenWorkbench;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchSlotTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COpenSlot_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CargoOpenWorkbenchSlotTargetActions _003C_003E4__this;

			private object _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly PersonalNotificationModel _notification;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly InputActions _inputActions;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly int _slotEntityId;

		private readonly int _slotInventoryEntityId;

		private readonly CargoOpenWorkbenchSlotModel _slot;

		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntities;

		private readonly BattleInputModel _battleInputModel;

		private readonly ObserverRequestModel _observerRequestModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly CargoOpenWorkbenchViewDescriptions _workbenchViewDescriptions;

		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly UpdaterPool _updaterPool;

		private bool _isRequested;

		private bool _isDisposed;

		[CompilerGenerated]
		private readonly TargetAction _003COpen_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CTake_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CTakeWithAttention_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CLoot_003Ek__BackingField;

		public TargetAction Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public TargetAction Take
		{
			[CompilerGenerated]
			get
			{
				return _003CTake_003Ek__BackingField;
			}
		}

		public TargetAction TakeWithAttention
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeWithAttention_003Ek__BackingField;
			}
		}

		public TargetAction Loot
		{
			[CompilerGenerated]
			get
			{
				return _003CLoot_003Ek__BackingField;
			}
		}

		public CargoOpenWorkbenchSlotTargetActions(int slotEntityId, int slotInventoryEntityId, CargoOpenWorkbenchSlotModel slot, BattleModel battle, BattleScreenContent content, GlobalModel globalModel, IRoomConnection battleRoomConnection, InputActions inputActions, GlobalLocalizationKeys localizationKeys, CargoWorkbenchTypeDescription workbenchType, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		private void TakeWithAttentionSlot()
		{
		}

		private void OnAttentionConfirm()
		{
		}

		private void TakeSlot()
		{
		}

		[AsyncStateMachine(typeof(_003COpenSlot_003Ed__23))]
		private void OpenSlot()
		{
		}

		private void LootSlot()
		{
		}

		private void LootInvalid(LocalizedString term, PersonalNotificationActionIds id)
		{
		}
	}
}
