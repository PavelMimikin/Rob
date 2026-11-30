using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using GameStates;
using Models.Models.RegionUserRealm;
using Models.References;
using Network.Connection;

namespace Game.Network
{
	public class SendPlatformUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSetPlatform_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SendPlatformUpdater _003C_003E4__this;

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

		private const long _cooldown = 1000L;

		private readonly GlobalModel _globalModel;

		private readonly IRoomConnection _regionUserRoomConnection;

		private readonly RoomConnectionInfo _regionUserConnectionInfo;

		private readonly PlatformDescription _targetPlatform;

		private readonly INow _now;

		private bool _isRequesting;

		private long _cooldownEndTs;

		public SendPlatformUpdater(GlobalModel globalModel, IRoomConnection regionUserRoomConnection, RoomConnectionInfo regionUserConnectionInfo)
		{
		}

		public void Update()
		{
		}

		private bool IsRealmLifetimeEnded(long now, RegionUserRealmModel realmModel)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CSetPlatform_003Ed__11))]
		private void SetPlatform()
		{
		}
	}
}
