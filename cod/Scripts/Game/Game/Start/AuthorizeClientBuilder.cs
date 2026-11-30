using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ClientCore.GhApiClient;
using Core;
using Game.Start.GameTokenProvider;
using Network.Config;
using Start;

namespace Game.Start
{
	public static class AuthorizeClientBuilder
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CBuild_003Ed__0 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<ITokenProvider> _003C_003Et__builder;

			public ViewContainer viewContainer;

			public IGhApiClient ghApiClient;

			public IScheduler scheduler;

			public NetworkConfig networkConfig;

			private Options _003Coptions_003E5__2;

			private TaskAwaiter<AuthorizationSetup> _003C_003Eu__1;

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

		[AsyncStateMachine(typeof(_003CBuild_003Ed__0))]
		public static Task<ITokenProvider> Build(ViewContainer viewContainer, IGhApiClient ghApiClient, IScheduler scheduler, NetworkConfig networkConfig)
		{
			return null;
		}
	}
}
