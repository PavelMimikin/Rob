using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Epic.OnlineServices.Authorization;
using Game.Global.EpicOnlineServices;

namespace Game.Battle.VoiceChat
{
	public class VoiceChatBattleDebugDeviceIdUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CResetDeviceId_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public VoiceChatBattleDebugDeviceIdUpdater _003C_003E4__this;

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

		private readonly EosDeviceIdAuthorizer _eosDeviceIdAuthorizer;

		private bool _isInProcess;

		public VoiceChatBattleDebugDeviceIdUpdater(EosGlobalModel eosGlobalModel)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CResetDeviceId_003Ed__5))]
		private void ResetDeviceId()
		{
		}
	}
}
