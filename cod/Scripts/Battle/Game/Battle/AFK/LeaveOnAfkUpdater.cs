using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Shared;
using Network.Connection;
using UnityEngine.InputSystem;

namespace Game.Battle.AFK
{
	public class LeaveOnAfkUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInterruptExit_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public LeaveOnAfkUpdater _003C_003E4__this;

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
		private struct _003CLeave_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public LeaveOnAfkUpdater _003C_003E4__this;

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

		private readonly InputAction _anyAction;

		private readonly float _afkTimeToLeaveBattle;

		private readonly IBattleEntitiesModel _battleModelBattleEntitiesModel;

		private readonly IRoomConnection _battle;

		private readonly NetworkStatusModel _networkStatusModel;

		private float _lastActionTime;

		private bool _leaveWasTriggered;

		private bool _isLeaveRequested;

		private bool _isInterruptExitRequested;

		public LeaveOnAfkUpdater(InputAction anyAction, float afkTimeToLeaveBattle, IBattleEntitiesModel battleModelBattleEntitiesModel, IRoomConnection battle, NetworkStatusModel networkStatusModel)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CInterruptExit_003Ed__11))]
		private void InterruptExit()
		{
		}

		[AsyncStateMachine(typeof(_003CLeave_003Ed__12))]
		private void Leave()
		{
		}
	}
}
