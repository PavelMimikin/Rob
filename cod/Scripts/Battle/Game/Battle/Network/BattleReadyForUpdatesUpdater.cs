using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.DataTickModel;
using Core.Updater;
using Framework.Value.Values;
using Game.Shared.Models;
using Models.Messages;
using Network.Connection;

namespace Game.Battle.Network
{
	public class BattleReadyForUpdatesUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendReadyForUpdates_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BattleReadyForUpdatesUpdater _003C_003E4__this;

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

		private readonly IRoomConnection _roomConnection;

		private readonly BattleReadyForUpdatesModel _readyForUpdatesModel;

		private readonly IDataTickModel _dataTickModel;

		private readonly LoadingModel _loadingModel;

		private readonly ReadyForUpdatesMessage _message;

		private bool _wasSend;

		private long _sendDataTickIndex;

		public BattleReadyForUpdatesUpdater(IRoomConnection roomConnection, BattleReadyForUpdatesModel readyForUpdatesModel, IDataTickModel dataTickModel, LoadingModel loadingModel)
		{
		}

		public void Update()
		{
		}

		private bool IsReadyForUpdates()
		{
			return false;
		}

		private bool IsUpdateAppliedAfterSend()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CSendReadyForUpdates_003Ed__11))]
		private void SendReadyForUpdates()
		{
		}

		private static bool IsTimeout(IValue reason)
		{
			return false;
		}
	}
}
