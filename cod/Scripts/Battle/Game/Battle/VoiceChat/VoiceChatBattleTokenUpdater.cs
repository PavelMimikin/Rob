using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Time;
using Core.Updater;
using GameStates;
using Models.Models.BattleEOS;
using Network.Connection;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleTokenUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendVoiceRoomTokenMessage_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public VoiceChatBattleTokenUpdater _003C_003E4__this;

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

		private const float _requestCooldown = 1f;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _timeModel;

		private readonly VoiceChatBattleRoomModel _voiceChatBattleRoomModel;

		private readonly IRoomConnection _battleRoomConnection;

		private readonly RoomConnectionInfo _battleConnectionInfo;

		private bool _isClientRequesting;

		private bool _isWaitingServerData;

		private float _cooldownEndTime;

		public VoiceChatBattleTokenUpdater(BattleModel battleModel, IRoomConnection battleRoomConnection, RoomConnectionInfo battleConnectionInfo)
		{
		}

		public void Update()
		{
		}

		private void UpdateVoiceRoomToken(BattleEOSModel eosServerModel)
		{
		}

		[AsyncStateMachine(typeof(_003CSendVoiceRoomTokenMessage_003Ed__12))]
		private void SendVoiceRoomTokenMessage()
		{
		}

		private void WaitForServerCredentialsUpdate(BattleEOSModel eosServerModel)
		{
		}
	}
}
