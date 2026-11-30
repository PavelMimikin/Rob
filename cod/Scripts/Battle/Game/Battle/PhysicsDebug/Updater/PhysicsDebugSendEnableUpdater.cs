using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.PhysicsDebug.Model;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Network.Connection;

namespace Game.Battle.PhysicsDebug.Updater
{
	public class PhysicsDebugSendEnableUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSetEnabled_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public PhysicsDebugSendEnableUpdater _003C_003E4__this;

			public bool isEnabled;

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

		private readonly PhysicsDebugModel _model;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private readonly IRoomConnection _roomConnection;

		private bool _lastEnabledState;

		public PhysicsDebugSendEnableUpdater(PhysicsDebugModel model, PhysicsDebugEnabledModel physicsDebugEnabledModel, IRoomConnection roomConnection)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetEnabled_003Ed__6))]
		private void SendSetEnabled(bool isEnabled)
		{
		}
	}
}
