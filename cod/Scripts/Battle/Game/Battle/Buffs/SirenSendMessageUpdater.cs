using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Network.Connection;

namespace Game.Battle.Buffs
{
	public class SirenSendMessageUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SirenSendMessageUpdater _003C_003E4__this;

			public int carEntityId;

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

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly BattleModel _battleModel;

		private readonly IRoomConnection _battleConnection;

		private bool _isInProcess;

		public SirenSendMessageUpdater(BattleModel battleModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection battleConnection)
		{
		}

		public void Update()
		{
		}

		private void WatchSiren()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__7))]
		private void SendMessage(int carEntityId)
		{
		}
	}
}
