using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Map
{
	public class AddMarkerPointerMapActionUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSetMessage_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AddMarkerPointerMapActionUpdater _003C_003E4__this;

			public Vector3 point;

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

		private readonly MapDialogModel _mapDialogModel;

		private readonly IRoomConnection _roomConnectionsBattle;

		private bool _isProgress;

		public AddMarkerPointerMapActionUpdater(MapDialogModel mapDialogModel, IRoomConnection roomConnectionsBattle)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSetMessage_003Ed__5))]
		private void SetMessage(Vector3 point)
		{
		}
	}
}
