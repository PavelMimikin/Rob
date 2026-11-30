using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AK.Wwise;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Localization;
using Game.Global.Notification;
using Models.Models.InteractEntity;
using Models.Models.Plot;
using Models.References.Vehicle;
using Network.Connection;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class GarageVehicleTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GarageVehicleTargetActions _003C_003E4__this;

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

		private const float SoundCooldown = 0.5f;

		private readonly GlobalModel _globalModel;

		private readonly int _entityId;

		private readonly IInteractEntityModel _interactEntityModel;

		private readonly GameObject _carSoundEmitter;

		private readonly LocalizationKeys _localizationKeys;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly BattleModel _battleModel;

		private readonly PlotModel _plotModel;

		private readonly InputActions _inputActions;

		private readonly Event _attemptToOpenClosedDoor;

		private readonly VehicleTypeDescription _vehicleTypeDescription;

		private float _cooldownTs;

		[CompilerGenerated]
		private readonly TargetAction _003CEnter_003Ek__BackingField;

		public TargetAction Enter
		{
			[CompilerGenerated]
			get
			{
				return _003CEnter_003Ek__BackingField;
			}
		}

		public GarageVehicleTargetActions(GlobalModel globalModel, int entityId, TargetPriorityViewDescription targetPriorityViewDescription, GameObject carSoundEmitter, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalizationKeys, IRoomConnection roomConnectionsBattle, BattleModel battleModel, PlotModel plotModel, InputActions inputActions, Event attemptToOpenClosedCarDoor, VehicleTypeDescription vehicleTypeDescription)
		{
		}

		private void SpawnVehicle()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__16))]
		private void SendMessage()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
