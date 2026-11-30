using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Localization;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.InteractEntity;
using Models.Models.Plot;
using Models.References.Vehicle;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class GarageParkingTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GarageParkingTargetActions _003C_003E4__this;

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

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly LocalizationKeys _localizationKeys;

		private readonly IInteractEntityModel _interactEntityModel;

		private readonly VehicleTypeDescription _vehicleTypeDescription;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly GlobalModel _globalModel;

		private readonly int _entityId;

		private readonly BattleModel _battleModel;

		private readonly PlotModel _plotModel;

		private readonly InputActions _inputActions;

		[CompilerGenerated]
		private readonly TargetAction _003CSpawn_003Ek__BackingField;

		public TargetAction Spawn
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawn_003Ek__BackingField;
			}
		}

		public GarageParkingTargetActions(GlobalModel globalModel, TargetPriorityViewDescription targetPriorityViewDescription, IRoomConnection roomConnectionsBattle, InputActions inputActions, LocalizedString actionKey, int entityId, BattleModel battleModel, PlotModel plotModel, PersonalNotificationModel personalNotificationModel, GlobalLocalizationKeys globalLocalizationKeys, LocalizationKeys localizationKeys, VehicleTypeDescription vehicleTypeDescription)
		{
		}

		private void UnavailableSpawnVehicle(LocalizedString obj, PersonalNotificationActionIds id)
		{
		}

		private void SpawnVehicle()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__17))]
		private void SendMessage()
		{
		}
	}
}
