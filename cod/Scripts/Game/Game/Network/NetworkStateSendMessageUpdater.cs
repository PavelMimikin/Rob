using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ClientCore.Models.DelayedResponsesModel;
using Core.Updater;
using Framework.Core.Either;
using Framework.Core.Now;
using Framework.Ecs.Message;
using Framework.Value.Values;
using Game.Shared;
using Network.Connection;

namespace Game.Network
{
	public class NetworkStateSendMessageUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CResolveResponse_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public IMessage message;

			public IEither<IValue, IValue> response;

			public NetworkStateSendMessageUpdater _003C_003E4__this;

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
		private struct _003CSendMessage_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public NetworkStateSendMessageUpdater _003C_003E4__this;

			public IRoomConnection roomConnection;

			public IMessage message;

			private object _003C_003Eu__1;

			private TaskAwaiter _003C_003Eu__2;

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

		private const int _delay = 1000;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly IDelayedResponsesModel _delayedResponsesModel;

		private readonly INow _now;

		private bool _inProgress;

		private long _lastMessageTs;

		public NetworkStateSendMessageUpdater(NetworkStatusModel networkStatusModel, INow now, IDelayedResponsesModel regionUserDelayedResponsesModel)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__8))]
		private void SendMessage(IRoomConnection roomConnection, IMessage message)
		{
		}

		[AsyncStateMachine(typeof(_003CResolveResponse_003Ed__9))]
		private Task ResolveResponse(IMessage message, IEither<IValue, IValue> response)
		{
			return null;
		}

		private static void Log(IMessage message, IEither<IValue, IValue> response)
		{
		}
	}
}
