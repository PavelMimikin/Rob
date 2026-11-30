using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Time;
using Core;
using Core.Updater;
using Epic.OnlineServices.Utils;
using Framework.Http.HttpTransport;
using Game.Device;
using Game.Global.Analytics;
using Game.Global.Models;
using Game.Global.Payments;
using Game.Global.PlayerPrefsFile;
using Game.Start;
using Game.Steam;
using Models.Models;
using Network;
using Network.Config;
using Network.Connection;
using Start;

namespace Game
{
	public class Game
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CStart_003Ed__38 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Game _003C_003E4__this;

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

		private readonly ViewContainer _viewContainer;

		private readonly IScheduler _scheduler;

		private readonly List<IUpdater> _updaters;

		private readonly InputDeviceResolver _inputDeviceResolver;

		private readonly IHttpTransport _httpTransport;

		private readonly ConnectGameLoggerModel _connectGameLogger;

		private readonly BuiltInStartGameProcessor _builtInStartGameProcessor;

		private readonly IEosPlatformInterfaceProvider _eosPlatformInterfaceProvider;

		private readonly IEosAuthorizer _eosAuthorizer;

		private readonly AnalyticsProviders _analyticsProviders;

		private readonly IUpdater _builtInUpdater;

		private readonly IUpdater _loadingScreenViewUpdater;

		private readonly StopwatchNow _realNow;

		private readonly GameErrorHandler _gameErrorHandler;

		private readonly GameExceptionHandlersBinder _gameExceptionHandlersBinder;

		private readonly ISteamAdapter _steamAdapter;

		private readonly ProxyConfigProvider _proxyConfigProvider;

		private StartGameProcessor _startGameProcessor;

		private RoomConnections _roomConnections;

		private ClientHost _userHost;

		private ClientHost _regionHost;

		private ClientHost _battleHost;

		private IServerAdapter _serverAdapter;

		private IDisposableUpdater _streamerModeUpdater;

		[CompilerGenerated]
		private readonly BuiltInModel _003CBuiltInModel_003Ek__BackingField;

		public BuiltInModel BuiltInModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBuiltInModel_003Ek__BackingField;
			}
		}

		public GameModel GameModel { get; private set; }

		public IPaymentsProcessor PaymentsProcessor { get; private set; }

		public RoomConnections RoomConnections
		{
			get
			{
				return null;
			}
		}

		private static bool IsConnectionKeptOnPause
		{
			get
			{
				return false;
			}
		}

		public Game(IScheduler scheduler, ViewContainer viewContainer)
		{
		}

		[AsyncStateMachine(typeof(_003CStart_003Ed__38))]
		public void Start()
		{
		}

		private void FailStart(StartGameError error)
		{
		}

		private void Init(GameConfig gameConfig, References references, ValueFileStorage settingsStorage)
		{
		}

		public void Stop()
		{
		}

		public void Pause()
		{
		}

		public void Unpause()
		{
		}

		public void ApplicationQuit()
		{
		}

		public void Update()
		{
		}
	}
}
