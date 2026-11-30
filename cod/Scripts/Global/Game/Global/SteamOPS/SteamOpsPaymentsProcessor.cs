using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Payments;
using ClientCore.SteamOps;
using ClientCore.SteamOps.Responses;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Game.Global.Payments;
using Game.Steam;
using GameStates;
using Models.References.Transaction;

namespace Game.Global.SteamOPS
{
	public class SteamOpsPaymentsProcessor : IPaymentsProcessor
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CAuthorize_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<PaymentError, OrderResponse>> _003C_003Et__builder;

			public string orderId;

			public SteamOpsPaymentsProcessor _003C_003E4__this;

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
		private struct _003CAuthorizeOrder_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<PaymentError, PurchaseModel>> _003C_003Et__builder;

			public PurchaseModel purchase;

			public SteamOpsPaymentsProcessor _003C_003E4__this;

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
		private struct _003CCreateOrder_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<PaymentError, PurchaseModel>> _003C_003Et__builder;

			public SteamOpsPaymentsProcessor _003C_003E4__this;

			public TransactionTierDescription tier;

			private TransactionDescription _003Ctransaction_003E5__2;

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
		private struct _003CFinalizeOrder_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<PaymentError, Unit>> _003C_003Et__builder;

			public SteamOpsPaymentsProcessor _003C_003E4__this;

			public string orderId;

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
		private struct _003CLoadStoreInfo_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<PaymentError, Unit>> _003C_003Et__builder;

			public SteamOpsPaymentsProcessor _003C_003E4__this;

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

		private readonly SteamOpsClient _client;

		private readonly PaymentsModel _paymentsModel;

		private readonly ConnectionState _connectionState;

		private readonly ISteamAdapter _steamAdapter;

		private IAwaiter<IEither<PaymentError, Unit>> _storeInfoAwaiter;

		public bool IsOverlayEnabled
		{
			get
			{
				return false;
			}
		}

		public SteamOpsPaymentsProcessor(ISteamOpsApiClient apiClient, PaymentsModel paymentsModel, ConnectionState connectionState, ISteamAdapter steamAdapter)
		{
		}

		public IAwaiter<IEither<PaymentError, Unit>> StoreInfo()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoadStoreInfo_003Ed__9))]
		private IAwaiter<IEither<PaymentError, Unit>> LoadStoreInfo()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CCreateOrder_003Ed__10))]
		public IAwaiter<IEither<PaymentError, PurchaseModel>> CreateOrder(TransactionTierDescription tier)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CAuthorizeOrder_003Ed__11))]
		public IAwaiter<IEither<PaymentError, PurchaseModel>> AuthorizeOrder(PurchaseModel purchase)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CFinalizeOrder_003Ed__12))]
		public IAwaiter<IEither<PaymentError, Unit>> FinalizeOrder(string orderId)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CAuthorize_003Ed__13))]
		private IAwaiter<IEither<PaymentError, OrderResponse>> Authorize(string orderId)
		{
			return null;
		}

		public bool CancelOrder(string orderId)
		{
			return false;
		}

		public bool ConfirmDelivery(string orderId)
		{
			return false;
		}
	}
}
