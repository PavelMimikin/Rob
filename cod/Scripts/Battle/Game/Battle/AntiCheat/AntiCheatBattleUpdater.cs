using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Epic.OnlineServices.AntiCheatClient;
using Game.Global.EpicOnlineServices;
using Network.Connection;

namespace Game.Battle.AntiCheat
{
	public class AntiCheatBattleUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessageToServer_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public AntiCheatBattleUpdater _003C_003E4__this;

			public byte[] data;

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

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly EosAntiCheatModel _antiCheatModel;

		private ulong _messageToServerNotificationId;

		public AntiCheatBattleUpdater(EosGlobalModel eosGlobalModel, IRoomConnection battleRoomConnection, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void BeginSession()
		{
		}

		private void EndSession()
		{
		}

		private void OnMessageToServer(ref OnMessageToServerCallbackInfo data)
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessageToServer_003Ed__9))]
		private void SendMessageToServer(byte[] data)
		{
		}

		private void ResolveMessagesFromServer()
		{
		}

		private void ReceiveMessageFromServer(byte[] data)
		{
		}
	}
}
