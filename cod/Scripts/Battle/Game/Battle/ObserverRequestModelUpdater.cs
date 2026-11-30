using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Framework.Ecs.Message;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Entities.Player.ProlongedActions;
using Game.Battle.Inventory;
using Network.Connection;

namespace Game.Battle
{
	public class ObserverRequestModelUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CObserveRequest_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ObserverRequestModelUpdater _003C_003E4__this;

			public int observableEntityId;

			private BlockedEntitiesModel _003CblockedEntitiesModel_003E5__2;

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
		private struct _003CSendMessage_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ObserverRequestModelUpdater _003C_003E4__this;

			public int entityId;

			public IMessage message;

			private BlockedEntitiesModel _003CblockedEntitiesModel_003E5__2;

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

		private readonly CarTrunkDistanceOpenModel _carTrunkDistanceOpenModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly ObserverRequestModel _observerRequestModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleModel _battleModel;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private int _plotContainerIdToClose;

		private int _trunkIdToClose;

		private int _storageBoxIdToClose;

		private bool _isRequesting;

		private bool _storageBoxToCloseIsBreach;

		public ObserverRequestModelUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionsBattle, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CObserveRequest_003Ed__14))]
		private void ObserveRequest(int observableEntityId)
		{
		}

		private void TryClosePlotContainer()
		{
		}

		private void TryCloseTrunk()
		{
		}

		private void TryCloseStorageBox()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__18))]
		private void SendMessage(IMessage message, int entityId)
		{
		}
	}
}
