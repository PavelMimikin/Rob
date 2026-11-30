using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.EntityModel.Plot;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Localization;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.InteractEntity;
using Models.Models.Plot;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class CarBenchTargetActions : IPlotInteractiveActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendRentMessage_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarBenchTargetActions _003C_003E4__this;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSpawnMessage_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarBenchTargetActions _003C_003E4__this;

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

		private readonly int _entityId;

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly PlotModel _plotModel;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly NotificationKeys _notificationKeys;

		private readonly InventoryDialogModel _dialogModel;

		private readonly IInteractEntityModel _interactEntityModel;

		private readonly InputActions _inputActions;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly IRoomConnection _battleRoomConnection;

		private bool _isSendingMessage;

		[CompilerGenerated]
		private readonly TargetAction _003CUseAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRentAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CCallAction_003Ek__BackingField;

		public TargetAction UseAction
		{
			[CompilerGenerated]
			get
			{
				return _003CUseAction_003Ek__BackingField;
			}
		}

		public TargetAction RentAction
		{
			[CompilerGenerated]
			get
			{
				return _003CRentAction_003Ek__BackingField;
			}
		}

		public TargetAction CallAction
		{
			[CompilerGenerated]
			get
			{
				return _003CCallAction_003Ek__BackingField;
			}
		}

		public CarBenchTargetActions(int entityId, GlobalModel globalModel, BattleModel battleModel, PlotModel plotModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, InventoryDialogModel dialogModel, IInteractEntityModel interactEntityModel, InputActions inputActions, IRoomConnection battleRoomConnection)
		{
		}

		private void OnRent()
		{
		}

		private void TryShowRentCodex()
		{
		}

		[AsyncStateMachine(typeof(_003CSendRentMessage_003Ed__26))]
		private void SendRentMessage()
		{
		}

		private void OnCall()
		{
		}

		[AsyncStateMachine(typeof(_003CSendSpawnMessage_003Ed__28))]
		private void SendSpawnMessage()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void OpenBench()
		{
		}
	}
}
