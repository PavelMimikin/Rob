using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Content.ContentWrappers;
using Core.Updater;
using Game.ScreenContent;
using Game.Shared;
using Game.Shared.Models;
using Inputs;
using UnityEngine;

namespace Game.LoadingScreen
{
	public class LoadingScreenUpdater : IUpdater
	{
		private enum ContentWaitResult
		{
			Ready = 0,
			ScreenChanged = 1,
			Timeout = 2
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadScreenContent_003Ed__26 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LoadingScreenUpdater _003C_003E4__this;

			private IScreenContentConfig _003Ccontent_003E5__2;

			private TaskAwaiter _003C_003Eu__1;

			private TaskAwaiter<ContentWaitResult> _003C_003Eu__2;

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
		private struct _003CUnloadContent_003Ed__27 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LoadingScreenUpdater _003C_003E4__this;

			private AsyncOperation _003Cunloading_003E5__2;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

			private TaskAwaiter _003C_003Eu__2;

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
		private struct _003CUpdateContent_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public LoadingScreenUpdater _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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
		private struct _003CWaitContentActual_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<ContentWaitResult> _003C_003Et__builder;

			public LoadingScreenUpdater _003C_003E4__this;

			public IScreenContentConfig content;

			private float _003CtimeoutTime_003E5__2;

			private bool _003Cwaited_003E5__3;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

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

		private const float _waitContentActualTimeoutSec = 30f;

		private static readonly int[] _longLoadingThresholdsSec;

		private readonly LoadingModel _model;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly InputHandlersManager _inputHandlersManager;

		private readonly ScreensContent _screensContent;

		private readonly HashSet<ILoadedContent> _loaded;

		private readonly LoadingScreenInputHandler _inputHandler;

		private ILoadScreen _loadScreen;

		private IDisposable _currentScreen;

		private bool _isLoadingContent;

		private bool _isInputShielded;

		private bool _isLoadingTracked;

		private float _loadingStartTime;

		private int _nextLongLoadingThresholdIndex;

		public LoadingScreenUpdater(LoadingModel model, NetworkStatusModel networkStatusModel, InputHandlersManager inputHandlersManager, ScreensContent screensContent)
		{
		}

		public void Update()
		{
		}

		private void StartLoadingTracking()
		{
		}

		private void UpdateLongLoadingLog()
		{
		}

		private void ShieldInput()
		{
		}

		private void UnshieldInput()
		{
		}

		private void InterruptLoadingScreen()
		{
		}

		private bool IsLoadScreenActual()
		{
			return false;
		}

		private void FailLoadingScreen()
		{
		}

		[AsyncStateMachine(typeof(_003CUpdateContent_003Ed__25))]
		private void UpdateContent()
		{
		}

		[AsyncStateMachine(typeof(_003CLoadScreenContent_003Ed__26))]
		private Task LoadScreenContent()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUnloadContent_003Ed__27))]
		private Task UnloadContent()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CWaitContentActual_003Ed__28))]
		private Task<ContentWaitResult> WaitContentActual(IScreenContentConfig content)
		{
			return null;
		}

		private Task LoadContent(IScreenContentConfig content)
		{
			return null;
		}

		private void DisposeCurrentScreen()
		{
		}

		~LoadingScreenUpdater()
		{
		}
	}
}
