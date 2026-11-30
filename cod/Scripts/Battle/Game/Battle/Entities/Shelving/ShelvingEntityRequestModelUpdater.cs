using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Game.Battle.Entities.Player.ProlongedActions;
using Game.Battle.Inventory;
using Models.Models.WorldEntities;
using Network.Connection;

namespace Game.Battle.Entities.Shelving
{
	public class ShelvingEntityRequestModelUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendOpenShelving_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ShelvingEntityRequestModelUpdater _003C_003E4__this;

			public int entityId;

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

		private readonly ShelvingsOpenModel _shelvingsOpenModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly BattleModel _battleModel;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private int _shelvingIdToClose;

		public ShelvingEntityRequestModelUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionsBattle, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void TryOpenShelving()
		{
		}

		[AsyncStateMachine(typeof(_003CSendOpenShelving_003Ed__11))]
		private void SendOpenShelving(int entityId)
		{
		}

		private void TryCloseShelving()
		{
		}

		private void SendCloseShelving(int entityId)
		{
		}
	}
}
