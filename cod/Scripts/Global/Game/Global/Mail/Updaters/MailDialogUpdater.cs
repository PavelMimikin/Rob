using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Mail.Models;
using Game.Global.SkinCenter;
using Game.Global.UI.Tooltip;
using Inputs;
using Models.Models.Coins;
using Models.Models.Mail;
using Network.Connection;
using UnityEngine;

namespace Game.Global.Mail.Updaters
{
	public class MailDialogUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadSprites_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public MailDialogModel dialogModel;

			public CancellationToken token;

			public SkinCenterSpriteContent spriteContent;

			public SkinCenterSpriteAtlasContent spriteAtlasContent;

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
		private struct _003CUnloadSprites_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public MailDialogModel dialogModel;

			public CancellationToken token;

			public SkinCenterSpriteContent spriteContent;

			public SkinCenterSpriteAtlasContent spriteAtlasContent;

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

		private readonly List<IUpdater> _updaters;

		public MailDialogUpdater(GlobalModel globalModel, MailboxModel mailboxModel, SkinCenterModel skinCenterModel, CoinsAccessModel coinsAccessModel, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, INow now, Transform parent, IRoomConnection roomConnection, IMailClaimAttachmentsStrategy claimAttachmentsStrategy, TooltipModel tooltipModel, IUpdater tooltipRenderUpdater, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		private static int FindNewestMailId(MailboxModel mailboxModel)
		{
			return 0;
		}

		[AsyncStateMachine(typeof(_003CLoadSprites_003Ed__3))]
		private static Task LoadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, MailDialogModel dialogModel)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUnloadSprites_003Ed__4))]
		private static Task UnloadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, MailDialogModel dialogModel)
		{
			return null;
		}

		public void Update()
		{
		}
	}
}
