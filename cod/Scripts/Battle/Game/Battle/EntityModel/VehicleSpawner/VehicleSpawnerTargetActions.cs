using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Models.BattleCharacter;
using Models.Models.InteractEntity;
using Models.References.Location.LocationVehiclesSpawnPoints;
using Models.References.Vehicle;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.VehicleSpawner
{
	public class VehicleSpawnerTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendRentMessage_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public VehicleSpawnerTargetActions _003C_003E4__this;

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
		private struct _003CSendSpawnCarMessage_003Ed__38 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public VehicleSpawnerTargetActions _003C_003E4__this;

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
		private struct _003CSendSpawnHelicopterMessage_003Ed__39 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public VehicleSpawnerTargetActions _003C_003E4__this;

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

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _entityId;

		private readonly TargetActionsLocalization _targetActionsKeys;

		private readonly NotificationKeys _notificationKeys;

		private readonly InputActions _inputActions;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly IRoomConnection _battleConnection;

		private readonly LocationVehicleSpawnPointDescription _locationVehicle;

		private readonly PersonalNotificationModel _personalNotification;

		private readonly IInteractEntityModel _interactEntityModel;

		private bool _isInProcess;

		[CompilerGenerated]
		private readonly bool _003CIsCarSpawner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CRentAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CSpawnAction_003Ek__BackingField;

		public bool IsCarSpawner
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCarSpawner_003Ek__BackingField;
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

		public TargetAction SpawnAction
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnAction_003Ek__BackingField;
			}
		}

		public VehicleSpawnerTargetActions(int entityId, GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent screenContent, InputActions inputActions, IRoomConnection battleConnection, LocationVehicleSpawnPointDescription locationVehicle, VehicleTypeDescription vehicleTypeDescription)
		{
		}

		private void OnRent()
		{
		}

		private void TryShowRentCodex()
		{
		}

		[AsyncStateMachine(typeof(_003CSendRentMessage_003Ed__25))]
		private void SendRentMessage()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		public bool CanSpawn()
		{
			return false;
		}

		private void SpawnCar()
		{
		}

		private void UnavailableCar(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void UnavailableSpawnCar(PersonalNotificationActionIds id)
		{
		}

		private bool CanSpawnCar()
		{
			return false;
		}

		private void SpawnHelicopter()
		{
		}

		private void UnavailableHelicopter(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void UnavailableSpawnHelicopter(PersonalNotificationActionIds id)
		{
		}

		private bool CanSpawnHelicopter()
		{
			return false;
		}

		private bool CheckCooldown(BattleCharacterModel battleCharacter)
		{
			return false;
		}

		private bool CheckCharacterIsCapable(BattleCharacterModel player)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CSendSpawnCarMessage_003Ed__38))]
		private void SendSpawnCarMessage()
		{
		}

		[AsyncStateMachine(typeof(_003CSendSpawnHelicopterMessage_003Ed__39))]
		private void SendSpawnHelicopterMessage()
		{
		}

		private bool GetHasVehicleToSpawn(BattleCharacterModel battleCharacterModel, VehicleTypeDescription vehicleTypeDescription)
		{
			return false;
		}

		private static bool HasSummonVehicle(BattleCharacterModel player, VehicleTypeDescription vehicleTypeDescription)
		{
			return false;
		}
	}
}
