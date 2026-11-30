using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Observer
{
	public class BattleObserverSendPositionUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BattleObserverSendPositionUpdater _003C_003E4__this;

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

		private const float _minSqrMagnitudeToSendMessage = 25f;

		private readonly ObserverInputModel _observerModel;

		private readonly IRoomConnection _roomConnectionsBattle;

		private bool _isInProgress;

		private Vector3 _lastPosition;

		public BattleObserverSendPositionUpdater(ObserverInputModel observerModel, IRoomConnection roomConnectionsBattle)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__7))]
		private void SendMessage()
		{
		}
	}
}
