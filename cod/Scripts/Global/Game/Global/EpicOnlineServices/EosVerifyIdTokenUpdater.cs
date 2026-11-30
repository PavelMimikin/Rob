using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Utils;

namespace Game.Global.EpicOnlineServices
{
	public class EosVerifyIdTokenUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUpdateToken_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public EosVerifyIdTokenUpdater _003C_003E4__this;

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

		private const float _requestCooldownWhenFailed = 1f;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly ConnectInterface _connectInterface;

		private readonly IEosAuthorizer _eosAuthorizer;

		private ulong _authExpirationNotificationId;

		private bool _isExpired;

		private bool _isInProcess;

		private float _cooldownEndTime;

		public EosVerifyIdTokenUpdater(GlobalModel globalModel, IEosAuthorizer eosAuthorizer)
		{
		}

		private void AddNotifyAuthExpiration()
		{
		}

		private void OnAuthTokenExpired(ref AuthExpirationCallbackInfo data)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CUpdateToken_003Ed__12))]
		private void UpdateToken()
		{
		}
	}
}
