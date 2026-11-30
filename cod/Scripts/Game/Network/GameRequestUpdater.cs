using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.GhApiClient;
using ClientCore.UrlSelectors;
using Core.Updater;
using Game.Global.Analytics;
using Game.Global.Models;
using Game.ReconnectScreen;
using GameStates;
using Network.Config;
using UnityEngine.Localization;

namespace Network
{
	public class GameRequestUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGame_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public string authToken;

			public GameRequestUpdater _003C_003E4__this;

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

		private readonly RoomConnectionInfo _userConnectionInfo;

		private readonly IGhApiClient _ghApiClient;

		private readonly IUrlSelector _ghUrlSelector;

		private readonly ConnectionState _connectionState;

		private readonly NetworkConfig _networkConfig;

		private readonly ReconnectDialogModel _reconnectDialogModel;

		private readonly LocalizedString _connectionLostDescription;

		private readonly ConnectGameLoggerModel _connectGameLoggerModel;

		private readonly AnalyticsGlobalModel _analyticsGlobalModel;

		private float _lastTimeoutRequestEndTs;

		private bool _isReconnectDialogRequested;

		public GameRequestUpdater(IGhApiClient ghApiClient, IUrlSelector ghUrlSelector, ConnectionState connectionState, NetworkConfig networkConfig, ReconnectDialogModel reconnectDialogModel, LocalizedString connectionLostDescription, ConnectGameLoggerModel connectGameLoggerModel, AnalyticsGlobalModel analyticsGlobalModel)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CGame_003Ed__13))]
		private void Game(string authToken)
		{
		}
	}
}
