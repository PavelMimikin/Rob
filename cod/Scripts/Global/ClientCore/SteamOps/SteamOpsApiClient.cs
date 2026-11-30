using System;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Payments;
using ClientCore.SteamOps.Requests;
using ClientCore.SteamOps.Responses;
using ClientCore.UrlSelectors;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.HttpTransport;

namespace ClientCore.SteamOps
{
	public class SteamOpsApiClient : ISteamOpsApiClient
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CAuthorizeOrder_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<PaymentError, OrderResponse>> _003C_003Et__builder;

			public string steamTicket;

			public SteamOpsApiClient _003C_003E4__this;

			public long orderId;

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
		private struct _003CCreateOrder_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<PaymentError, OrderResponse>> _003C_003Et__builder;

			public string steamTicket;

			public CreateOrderRequest request;

			public SteamOpsApiClient _003C_003E4__this;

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
		private struct _003CSend_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<string, HttpResponse>> _003C_003Et__builder;

			public SteamOpsApiClient _003C_003E4__this;

			public string path;

			public int attemptsCount;

			public byte[] content;

			public HttpMethod method;

			[TupleElementNames(new string[] { "Key", "Value" })]
			public ValueTuple<string, string>[] headers;

			private int _003Cattempt_003E5__2;

			private Uri _003Curi_003E5__3;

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
		private struct _003CStoreInfo_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<PaymentError, StoreInfoResponse>> _003C_003Et__builder;

			public string steamTicket;

			public SteamOpsApiClient _003C_003E4__this;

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

		private const int _singleAttempt = 1;

		private readonly IHttpTransport _transport;

		private readonly IUrlSelector _urlSelector;

		private readonly int _storeInfoAttemptsCount;

		public SteamOpsApiClient(IHttpTransport transport, IUrlSelector urlSelector, int storeInfoAttemptsCount)
		{
		}

		[AsyncStateMachine(typeof(_003CStoreInfo_003Ed__5))]
		public IAwaiter<IEither<PaymentError, StoreInfoResponse>> StoreInfo(string steamTicket)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CCreateOrder_003Ed__6))]
		public IAwaiter<IEither<PaymentError, OrderResponse>> CreateOrder(string steamTicket, CreateOrderRequest request)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CAuthorizeOrder_003Ed__7))]
		public IAwaiter<IEither<PaymentError, OrderResponse>> AuthorizeOrder(string steamTicket, long orderId)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSend_003Ed__8))]
		private IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, string path, [TupleElementNames(new string[] { "Key", "Value" })] ValueTuple<string, string>[] headers, byte[] content, int attemptsCount)
		{
			return null;
		}

		private static bool IsRetryable(IEither<string, HttpResponse> response)
		{
			return false;
		}

		private static string FailReason(IEither<string, HttpResponse> response)
		{
			return null;
		}

		private IEither<PaymentError, T> Parse<T>(IEither<string, HttpResponse> response)
		{
			return null;
		}
	}
}
