using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.GhApiClient;
using Core;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Steamworks;

namespace Game.Start.GameTokenProvider
{
	public class SteamTokenProvider : ITokenProvider
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProvide_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, string>> _003C_003Et__builder;

			public SteamTokenProvider _003C_003E4__this;

			private byte[] _003CticketBuffer_003E5__2;

			private uint _003CticketSize_003E5__3;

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

		private const int _ticketBufferSize = 1024;

		private readonly IGhApiClient _ghApiClient;

		private readonly IScheduler _scheduler;

		private readonly TimeSpan _ticketTimeout;

		private readonly Callback<GetAuthSessionTicketResponse_t> _callback;

		private HAuthTicket _ticket;

		private EResult? _ticketResult;

		public SteamTokenProvider(IGhApiClient ghApiClient, IScheduler scheduler, TimeSpan ticketTimeout)
		{
		}

		[AsyncStateMachine(typeof(_003CProvide_003Ed__8))]
		public IAwaiter<IEither<StartGameError, string>> Provide()
		{
			return null;
		}

		private void OnGetAuthSessionTicketResponse(GetAuthSessionTicketResponse_t param)
		{
		}

		private void CancelTicket()
		{
		}
	}
}
