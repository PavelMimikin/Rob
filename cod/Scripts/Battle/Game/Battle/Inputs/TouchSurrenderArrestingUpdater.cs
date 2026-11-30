using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Network.Connection;

namespace Game.Battle.Inputs
{
	public class TouchSurrenderArrestingUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public TouchSurrenderArrestingUpdater _003C_003E4__this;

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

		private readonly InputModel _surrenderArrestingInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IRoomConnection _roomConnectionBattle;

		private bool _isRequest;

		public TouchSurrenderArrestingUpdater(InputModel surrenderArrestingInputModel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionBattle)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__6))]
		private void SendMessage()
		{
		}
	}
}
