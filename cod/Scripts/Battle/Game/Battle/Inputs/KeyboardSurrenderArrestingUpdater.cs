using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Arrest;
using Network.Connection;

namespace Game.Battle.Inputs
{
	public class KeyboardSurrenderArrestingUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public KeyboardSurrenderArrestingUpdater _003C_003E4__this;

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

		private readonly PlayerSurrenderArrestViewDescription _playerSurrenderArrestViewDescription;

		private readonly INow _now;

		private bool _isRequest;

		private double _holdEndTs;

		public KeyboardSurrenderArrestingUpdater(InputModel surrenderArrestingInputModel, PlayerSurrenderArrestViewDescription playerSurrenderArrestViewDescription, IBattleEntitiesModel battleEntitiesModel, INow now, IRoomConnection roomConnectionBattle)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__9))]
		private void SendMessage()
		{
		}
	}
}
