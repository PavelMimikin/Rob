using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Analytics.Providers;
using ClientCore.Time;
using Core.Updater;
using Game.Global.Models;
using GameStates;
using Network.Connection;

namespace Game.Global.EpicOnlineServices
{
	public class EosRegionUserTokenUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSyncTokenWithServer_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public EosRegionUserTokenUpdater _003C_003E4__this;

			private string _003CjsonWebToken_003E5__2;

			private string _003CproductUserId_003E5__3;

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

		private readonly RegionUserModel _regionUserModel;

		private readonly UserTimeModel _regionUserTimeModel;

		private readonly EosGlobalModel _eosGlobalModel;

		private readonly RoomConnectionInfo _regionUserConnectionInfo;

		private readonly IRoomConnection _regionRoomConnection;

		private readonly IFluentAnalyticsBatchProvider _analyticsProvider;

		private bool _isRequesting;

		private float _cooldownEndTime;

		public EosRegionUserTokenUpdater(GlobalModel globalModel, RoomConnectionInfo regionUserConnectionInfo, IRoomConnection regionRoomConnection)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSyncTokenWithServer_003Ed__11))]
		private void SyncTokenWithServer()
		{
		}
	}
}
