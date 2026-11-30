using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Network.Connection;

namespace Game.Battle.Inputs
{
	public class GetOutHiddenObjectInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CStartGetOut_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GetOutHiddenObjectInputUpdater _003C_003E4__this;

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

		private readonly InputModel _getOutHideObjectInputModel;

		private readonly IRoomConnection _roomConnectionsBattle;

		private bool _isRequesting;

		public GetOutHiddenObjectInputUpdater(IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionsBattle, InputModel getOutHideObjectInputModel)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CStartGetOut_003Ed__6))]
		private void StartGetOut()
		{
		}
	}
}
