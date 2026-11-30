using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Payments;
using ClientCore.SteamOps;
using ClientCore.SteamOps.Requests;
using ClientCore.SteamOps.Responses;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Game.Steam;
using Models.References.Steam;
using Models.References.Transaction;

namespace Game.Global.SteamOPS
{
	public class SteamOpsClient
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSend_003Ed__7<T> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<PaymentError, T>> _003C_003Et__builder;

			public Func<string, IAwaiter<IEither<PaymentError, T>>> request;

			private SteamWebApiTicketProvider _003CticketProvider_003E5__2;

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
		private struct _003CStoreInfo_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<PaymentError, StoreInfoResponse>> _003C_003Et__builder;

			public SteamOpsClient _003C_003E4__this;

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

		private const string _ticketIdentity = "store";

		private readonly ISteamOpsApiClient _apiClient;

		private StoreInfoResponse _storeInfoData;

		public SteamOpsClient(ISteamOpsApiClient apiClient)
		{
		}

		[AsyncStateMachine(typeof(_003CStoreInfo_003Ed__4))]
		public IAwaiter<IEither<PaymentError, StoreInfoResponse>> StoreInfo()
		{
			return null;
		}

		public IAwaiter<IEither<PaymentError, OrderResponse>> CreateOrder(string uid, TransactionDescription transaction, SteamLanguageDescription language)
		{
			return null;
		}

		public IAwaiter<IEither<PaymentError, OrderResponse>> AuthorizeOrder(long orderId)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSend_003Ed__7<>))]
		private IAwaiter<IEither<PaymentError, T>> Send<T>(Func<string, IAwaiter<IEither<PaymentError, T>>> request)
		{
			return null;
		}

		private bool TryBuildOrderRequest(string uid, TransactionDescription transaction, SteamLanguageDescription language, out CreateOrderRequest request, out PaymentError error)
		{
			request = null;
			error = null;
			return false;
		}
	}
}
