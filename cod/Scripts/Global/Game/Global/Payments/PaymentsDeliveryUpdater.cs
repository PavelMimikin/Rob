using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Models.Models.UsedTransactions;
using Network.Connection;

namespace Game.Global.Payments
{
	public class PaymentsDeliveryUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRemoveConfirmedTransaction_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PaymentsDeliveryUpdater _003C_003E4__this;

			public PurchaseModel purchase;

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

		private readonly UsedTransactionsModel _usedTransactionsModel;

		private readonly PaymentsModel _paymentsModel;

		private readonly IRoomConnection _roomConnection;

		private readonly HashSet<string> _failedTransactionIds;

		private bool _isRequesting;

		public PaymentsDeliveryUpdater(UsedTransactionsModel usedTransactionsModel, PaymentsModel paymentsModel, IRoomConnection roomConnection)
		{
		}

		public void Update()
		{
		}

		private void ReadDeliveredTransactions()
		{
		}

		private bool TryGetConfirmedPurchase(out PurchaseModel purchase)
		{
			purchase = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CRemoveConfirmedTransaction_003Ed__9))]
		private void RemoveConfirmedTransaction(PurchaseModel purchase)
		{
		}

		private void RemoveFinishedPurchases()
		{
		}
	}
}
