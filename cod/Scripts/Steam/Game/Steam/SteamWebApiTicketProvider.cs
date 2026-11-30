using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Steamworks;

namespace Game.Steam
{
	public class SteamWebApiTicketProvider : IDisposable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProvide_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<string, string>> _003C_003Et__builder;

			public SteamWebApiTicketProvider _003C_003E4__this;

			public string identity;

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

		private readonly Callback<GetTicketForWebApiResponse_t> _callback;

		private Awaiter<IEither<string, string>> _awaiter;

		private HAuthTicket _authTicket;

		[AsyncStateMachine(typeof(_003CProvide_003Ed__4))]
		public IAwaiter<IEither<string, string>> Provide(string identity)
		{
			return null;
		}

		private void OnGetTicketForWebApiResponse(GetTicketForWebApiResponse_t response)
		{
		}

		public void Dispose()
		{
		}

		public void Cancel()
		{
		}
	}
}
