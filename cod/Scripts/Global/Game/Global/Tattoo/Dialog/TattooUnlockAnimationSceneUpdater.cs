using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Reputation;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.Tutorial;
using UnityEngine;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockAnimationSceneUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadSubsegmentMask_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public TattooUnlockAnimationSceneUpdater _003C_003E4__this;

			private NotInstantiateLoadedContent<Texture2D> _003Cmask_003E5__2;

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
		private struct _003COpenBlackScreen_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public TattooUnlockAnimationSceneUpdater _003C_003E4__this;

			private ISkinLoadingModel _003CcustomizationLoadingModel_003E5__2;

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
		private struct _003CStartAnimation_003Ed__15 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public TattooUnlockAnimationSceneUpdater _003C_003E4__this;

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

		private const float _showDialogTimeSeconds = 5.75f;

		private readonly TattooUnlockDialogView _view;

		private readonly TattooUnlockDialogModel _dialogModel;

		private readonly ImprisonmentAwardClaimStateModel _claimStateModel;

		private readonly ReputationDialogModel _reputationDialogModel;

		private readonly TutorialModel _tutorialModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly SceneContent<TattooUnlockSceneView> _tattooUnlockScene;

		private readonly TattooUnlockSceneView _tattooUnlockSceneView;

		private NotInstantiateLoadedContent<Texture2D> _subsegmentMask;

		private bool _isDisposed;

		public TattooUnlockAnimationSceneUpdater(TattooUnlockDialogView view, GlobalModel globalModel, GlobalScreenContent globalScreenContent, SceneContent<TattooUnlockSceneView> tattooUnlockScene, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private bool TryExitOnUnlockFailed()
		{
			return false;
		}

		private bool IsOpenBlackScreenActual()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CStartAnimation_003Ed__15))]
		private void StartAnimation()
		{
		}

		private void OpenAnimationScene()
		{
		}

		[AsyncStateMachine(typeof(_003COpenBlackScreen_003Ed__17))]
		private void OpenBlackScreen()
		{
		}

		[AsyncStateMachine(typeof(_003CLoadSubsegmentMask_003Ed__18))]
		private Task LoadSubsegmentMask()
		{
			return null;
		}

		private void ExitAnimationScene()
		{
		}
	}
}
