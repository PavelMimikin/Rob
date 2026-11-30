using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.Entities.BuyerEntity;
using Game.Battle.Inventory;
using Game.Shared.Models;
using Network.Connection;

namespace Game.Battle.Buyer
{
	public class BuyerMessageSenderUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTrySendFinalizeSellDealMessage_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BuyerMessageSenderUpdater _003C_003E4__this;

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

		private readonly IRoomConnection _battleConnection;

		private readonly int _entityId;

		private readonly BuyerDialogUpdaterView _view;

		private readonly InventoryDialogModel _inventoryDialogModel;

		private readonly BuyerCashLootNodeEntityModel _cashLootNodeModel;

		private readonly BattleUISoundModel _battleUiSoundModel;

		private readonly IUpdater _updater;

		private bool _isRequested;

		public BuyerMessageSenderUpdater(CurrentInventoryModel.Buyer currentInventoryModel, BattleModel battleModel, IRoomConnection battleConnection, BuyerDialogUpdaterView view, InventoryDialogModel inventoryDialogModel, InputActions inputActions, BuyerCashLootNodeEntityModel cashLootNodeModel)
		{
		}

		public void Update()
		{
		}

		private void OnDeal()
		{
		}

		[AsyncStateMachine(typeof(_003CTrySendFinalizeSellDealMessage_003Ed__11))]
		private void TrySendFinalizeSellDealMessage()
		{
		}
	}
}
