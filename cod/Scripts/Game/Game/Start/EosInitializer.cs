using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Epic.OnlineServices.Utils;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Game.Global.EpicOnlineServices;
using Network.Config;

namespace Game.Start
{
	public class EosInitializer : IEosInitializer
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<StartGameError> _003C_003Et__builder;

			public Options options;

			public EosInitializer _003C_003E4__this;

			public EosConfig eosConfig;

			private EosOptions _003CeosOptions_003E5__2;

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

		private readonly EosGlobalModel _model;

		private readonly IEosPlatformInterfaceProvider _platformInterfaceProvider;

		private readonly IEosAuthorizer _eosAuthorizer;

		public EosInitializer(EosGlobalModel model, IEosPlatformInterfaceProvider platformInterfaceProvider, IEosAuthorizer eosAuthorizer)
		{
		}

		[AsyncStateMachine(typeof(_003CInitialize_003Ed__4))]
		public IAwaiter<StartGameError> Initialize(Options options, EosConfig eosConfig)
		{
			return null;
		}
	}
}
