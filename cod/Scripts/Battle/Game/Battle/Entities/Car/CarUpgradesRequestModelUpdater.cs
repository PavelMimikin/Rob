using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Game.Battle.Entities.Car.Models;
using Game.Battle.Entities.Player.ProlongedActions;
using Game.Battle.Inventory;
using Network.Connection;

namespace Game.Battle.Entities.Car
{
	public class CarUpgradesRequestModelUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendOpenHoodFlag_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarUpgradesRequestModelUpdater _003C_003E4__this;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendOpenPlotHoodFlag_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarUpgradesRequestModelUpdater _003C_003E4__this;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendOpenPlotTrunkFlag_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public int vehicleId;

			public CarUpgradesRequestModelUpdater _003C_003E4__this;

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
		private struct _003CSendOpenPlotUndercarriageFlag_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarUpgradesRequestModelUpdater _003C_003E4__this;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendOpenTrunkFlag_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public int vehicleId;

			public CarUpgradesRequestModelUpdater _003C_003E4__this;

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
		private struct _003CSendOpenUndercarriageFlag_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CarUpgradesRequestModelUpdater _003C_003E4__this;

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

		private readonly CarUpgradesHolderOpenModel _carUpgradesHolderOpenModel;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly ProlongedActionProcessModel _prolongedActionProcessModel;

		private int _carUpgradesHolderIdToClose;

		private bool _isCarUpgradesHoldersPlotCar;

		public CarUpgradesRequestModelUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionsBattle, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void TryCloseHood()
		{
		}

		private void TryOpenHood(bool isPlot)
		{
		}

		[AsyncStateMachine(typeof(_003CSendOpenHoodFlag_003Ed__11))]
		private void SendOpenHoodFlag(int entityId)
		{
		}

		[AsyncStateMachine(typeof(_003CSendOpenPlotHoodFlag_003Ed__12))]
		private void SendOpenPlotHoodFlag(int entityId)
		{
		}

		private void SendCloseHoodFlag(int entityId)
		{
		}

		private void SendClosePlotHoodFlag(int entityId)
		{
		}

		private void TryCloseUndercarriage()
		{
		}

		private void TryOpenUndercarriage(bool isPlot)
		{
		}

		[AsyncStateMachine(typeof(_003CSendOpenUndercarriageFlag_003Ed__17))]
		private void SendOpenUndercarriageFlag(int entityId)
		{
		}

		[AsyncStateMachine(typeof(_003CSendOpenPlotUndercarriageFlag_003Ed__18))]
		private void SendOpenPlotUndercarriageFlag(int entityId)
		{
		}

		private void SendCloseUndercarriageFlag(int entityId)
		{
		}

		private void SendClosePlotUndercarriageFlag(int entityId)
		{
		}

		private void TryCloseTrunk()
		{
		}

		private void TryOpenTrunk(bool isPlot)
		{
		}

		[AsyncStateMachine(typeof(_003CSendOpenPlotTrunkFlag_003Ed__23))]
		private void SendOpenPlotTrunkFlag(int vehicleId)
		{
		}

		[AsyncStateMachine(typeof(_003CSendOpenTrunkFlag_003Ed__24))]
		private void SendOpenTrunkFlag(int vehicleId)
		{
		}

		private void SendCloseTrunkFlag(int entityId)
		{
		}

		private void SendClosePlotTrunkFlag(int entityId)
		{
		}
	}
}
