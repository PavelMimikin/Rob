using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Player.Bollard;
using Game.Battle.Inputs;
using Models.Data.Role;
using Network.Connection;

namespace Game.Battle.Player
{
	public class BollardInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BollardInputUpdater _003C_003E4__this;

			public int bollardId;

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

		private readonly InputModel _bollardInputModel;

		private readonly BollardActiveModel _bollardActiveModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CopsRoleData _copsRoleData;

		private readonly IRoomConnection _roomConnection;

		private readonly ISetNow _now;

		private bool _isInProgress;

		public BollardInputUpdater(InputModel bollardInputModel, BollardActiveModel bollardActiveModel, IRoomConnection roomConnection, ISetNow now)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__9))]
		private void SendMessage(int bollardId)
		{
		}
	}
}
