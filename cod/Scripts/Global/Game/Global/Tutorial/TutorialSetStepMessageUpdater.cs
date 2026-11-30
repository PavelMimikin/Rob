using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Game.Global.Localization;
using Game.Global.Models.Screens;
using Game.Shared.Models;
using Models.References;
using Network.Connection;

namespace Game.Global.Tutorial
{
	public class TutorialSetStepMessageUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendTutorialStep_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public TutorialSetStepMessageUpdater _003C_003E4__this;

			public TutorialStepDescription step;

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

		private readonly TutorialModel _tutorialModel;

		private readonly ScreensModel _screensModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly IRoomConnection _roomConnection;

		private TutorialStepDescription _tutorialStep;

		private bool _isRequesting;

		private bool _canSentNotification;

		private bool _isDisable;

		private TutorialStepDescription _lastSentNotificationByStep;

		public TutorialSetStepMessageUpdater(TutorialModel tutorialModel, ScreensModel screensModel, PersonalNotificationModel personalNotificationModel, GlobalLocalizationKeys globalLocalizationKeys, IRoomConnection roomConnection, IRegisterDisposable registerDisposable)
		{
		}

		private void Disable()
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendTutorialStep_003Ed__13))]
		private void SendTutorialStep(TutorialStepDescription step)
		{
		}
	}
}
