using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.GhApiClient;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Game.Global.Auth;

namespace Game.Start.GameTokenProvider
{
	public class DevelopTokenProvider : ITokenProvider
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProvide_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, string>> _003C_003Et__builder;

			public DevelopTokenProvider _003C_003E4__this;

			private string _003CgameToken_003E5__2;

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

		private readonly GameTokenStorage _gameTokenStorage;

		private readonly IGhApiClient _ghApiClient;

		public DevelopTokenProvider(GameTokenStorage gameTokenStorage, IGhApiClient ghApiClient)
		{
		}

		[AsyncStateMachine(typeof(_003CProvide_003Ed__3))]
		public IAwaiter<IEither<StartGameError, string>> Provide()
		{
			return null;
		}
	}
}
