using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Analytics.GameStart;
using ClientCore.GhApiClient;
using ClientCore.UrlSelectors;
using Core;
using Epic.OnlineServices.AntiCheatClient;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Game.Global.Hardware;
using Game.Global.PlayerPrefsFile;
using Game.Global.Settings;
using Game.MobileConnectionDialog;
using Game.Shared;
using Game.Start.GameTokenProvider;
using Network.Config;
using Network.Connections;
using Start;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Game.Start
{
	public class StartGameProcessor
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCheckHardware_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<bool> _003C_003Et__builder;

			public StartGameProcessor _003C_003E4__this;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDownloadAndCache_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, Unit>> _003C_003Et__builder;

			public StartGameProcessor _003C_003E4__this;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private object _003C_003Eu__2;

			private IList<IResourceLocation> _003Clocations_003E5__2;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadAndInstantiateGameObject_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public string key;

			private AsyncOperationHandle<GameObject> _003Chandle_003E5__2;

			private TaskAwaiter<GameObject> _003C_003Eu__1;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProcess_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, Unit>> _003C_003Et__builder;

			public StartGameProcessor _003C_003E4__this;

			public SettingsModel settings;

			private string _003CauthToken_003E5__2;

			private object _003C_003Eu__1;

			private TaskAwaiter<ITokenProvider> _003C_003Eu__2;

			private TaskAwaiter _003C_003Eu__3;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CResolveAuthToken_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, string>> _003C_003Et__builder;

			public StartGameProcessor _003C_003E4__this;

			public ITokenProvider tokenProvider;

			public int urlsCount;

			private List<StartGameError> _003Cerrors_003E5__2;

			private int _003Cattempt_003E5__3;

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

		[CompilerGenerated]
		private sealed class _003CWaitForScreen_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public StartGameProcessor _003C_003E4__this;

			public IDeferred<Unit> awaiter;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CWaitForScreen_003Ed__25(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private readonly GameModel _gameModel;

		private readonly ViewContainer _viewContainer;

		private readonly ScreenManager _screenManager;

		private readonly NetworkConfig _networkConfig;

		private readonly IScheduler _scheduler;

		private readonly IRoomConnections _roomConnections;

		private readonly IGhApiClient _ghApiClient;

		private readonly IUrlSelector _ghUrlSelector;

		private readonly RemoteContentDownloader _remoteContentDownloader;

		private readonly MobileConnectionDialogModel _mobileConnectionDialogModel;

		private readonly ValueFileStorage _settingsDataStorage;

		private readonly BuiltInModel _builtInModel;

		private readonly GameErrorHandler _gameErrorHandler;

		public StartGameProcessor(BuiltInModel builtInModel, GameModel gameModel, ViewContainer viewContainer, ScreenManager screenManager, Options options, ValueFileStorage settingsDataStorage, NetworkConfig networkConfig, IScheduler scheduler, IRoomConnections roomConnections, IGhApiClient ghApiClient, IUrlSelector ghUrlSelector, GameErrorHandler gameErrorHandler)
		{
		}

		[AsyncStateMachine(typeof(_003CProcess_003Ed__14))]
		public IAwaiter<IEither<StartGameError, Unit>> Process(SettingsModel settings)
		{
			return null;
		}

		private void SendViolationType(AntiCheatClientViolationType violationType)
		{
		}

		private static bool IsHardwareCheckSkipped()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CCheckHardware_003Ed__17))]
		private IAwaiter<bool> CheckHardware()
		{
			return null;
		}

		private HardwareIssue FindHardwareIssue(HardwareInfo hardwareInfo)
		{
			return HardwareIssue.None;
		}

		[AsyncStateMachine(typeof(_003CDownloadAndCache_003Ed__19))]
		private IAwaiter<IEither<StartGameError, Unit>> DownloadAndCache()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CResolveAuthToken_003Ed__20))]
		private IAwaiter<IEither<StartGameError, string>> ResolveAuthToken(ITokenProvider tokenProvider, int urlsCount)
		{
			return null;
		}

		private static IEither<StartGameError, Unit> Left(StartGameError error)
		{
			return null;
		}

		private void InstantiateFrameStatistics()
		{
		}

		private void InstantiateCheatManager()
		{
		}

		[AsyncStateMachine(typeof(_003CLoadAndInstantiateGameObject_003Ed__24))]
		private static void LoadAndInstantiateGameObject(string key)
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForScreen_003Ed__25))]
		private IEnumerator WaitForScreen(IDeferred<Unit> awaiter)
		{
			return null;
		}

		private void ChangeStartLoadingStepByNetwork()
		{
		}

		private static GameStartStep ToGameStartStep(NetworkStep step)
		{
			return GameStartStep.Start;
		}

		private static string[] GetGameLocalization()
		{
			return null;
		}
	}
}
