using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Common;
using Game.Global.Codex.Models;
using Game.Global.ModalDialog;
using Game.Global.Settings;
using Game.Shared.Models;
using Models.References;
using Network.Connection;
using UI;

namespace Game.Global.Codex.Updaters
{
	public class CodexModalHintsUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUnlockCodexEntry_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CodexModalHintsUpdater _003C_003E4__this;

			public CodexDescription codex;

			public bool isFinished;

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

		private readonly IRoomConnection _roomConnection;

		private readonly InputActions _inputActions;

		private readonly GameSettingsModel _gameSettingsModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly CodexDialogModel _codexDialogModel;

		private readonly CodexViewDescriptions _codexViewDescriptions;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly PresentationModel _presentationModel;

		private readonly IText _okString;

		private readonly HashSet<CodexDescription> _inProgress;

		public CodexModalHintsUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, IRoomConnection roomConnection, InputActions inputActions)
		{
		}

		public void Update()
		{
		}

		private void ShowHint(CodexDescription page, Action action, CodexViewDescription viewDescription)
		{
		}

		[AsyncStateMachine(typeof(_003CUnlockCodexEntry_003Ed__14))]
		private void UnlockCodexEntry(CodexDescription codex, bool isFinished)
		{
		}
	}
}
