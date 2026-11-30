using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Ghl;
using ClientCore.Http;
using ClientCore.UrlSelectors;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.HttpTransport;

namespace ClientCore.GhApiClient
{
	public class GhApiClient : IGhApiClient
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGame_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<HttpFail, GameResponse>> _003C_003Et__builder;

			public GhApiClient _003C_003E4__this;

			public string authToken;

			private string _003Curl_003E5__2;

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
		private struct _003CLoginSteam_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<HttpFail, LoginResponse>> _003C_003Et__builder;

			public GhApiClient _003C_003E4__this;

			public string ticket;

			private string _003Curl_003E5__2;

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
		private struct _003CLoginTest_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<HttpFail, LoginResponse>> _003C_003Et__builder;

			public GhApiClient _003C_003E4__this;

			public string uid;

			private string _003Curl_003E5__2;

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

		private readonly IHttpTransport _transport;

		private readonly IUrlSelector _urlSelector;

		public GhApiClient(IHttpTransport transport, IUrlSelector urlSelector)
		{
		}

		[AsyncStateMachine(typeof(_003CGame_003Ed__3))]
		public IAwaiter<IEither<HttpFail, GameResponse>> Game(string authToken)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoginTest_003Ed__4))]
		public IAwaiter<IEither<HttpFail, LoginResponse>> LoginTest(string uid)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoginSteam_003Ed__5))]
		public IAwaiter<IEither<HttpFail, LoginResponse>> LoginSteam(string ticket)
		{
			return null;
		}

		private static Uri BuildUri(string url, string path, [TupleElementNames(new string[] { "Key", "Value" })] ValueTuple<string, string>[] arguments)
		{
			return null;
		}

		private IEither<HttpFail, GameResponse> GameFailed(HttpFail httpFail)
		{
			return null;
		}

		private IEither<HttpFail, LoginResponse> LoginFailed(HttpFail httpFail)
		{
			return null;
		}
	}
}
