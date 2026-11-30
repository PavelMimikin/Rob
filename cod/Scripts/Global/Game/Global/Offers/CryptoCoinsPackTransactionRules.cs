using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Value.Values;
using Game.Global.Payments;
using Models.References;
using Models.References.Steam;
using Models.References.Transaction;

namespace Game.Global.Offers
{
	public static class CryptoCoinsPackTransactionRules
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPurchaseTransaction_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<IValue, IValue>> _003C_003Et__builder;

			public IPaymentsProcessor paymentsProcessor;

			public TransactionDescription transaction;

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

		public static TransactionDescription GetTransaction(CryptoCoinsPackDescription pack)
		{
			return null;
		}

		public static string GetPriceText(TransactionDescription transaction, SteamCurrencyDescription currency)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CPurchaseTransaction_003Ed__2))]
		public static IAwaiter<IEither<IValue, IValue>> PurchaseTransaction(TransactionDescription transaction, IPaymentsProcessor paymentsProcessor)
		{
			return null;
		}
	}
}
