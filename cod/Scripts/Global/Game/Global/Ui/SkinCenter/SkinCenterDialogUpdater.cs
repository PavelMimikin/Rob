using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Content;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Debt;
using Game.Global.ImprisonmentYears;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.UI.Models;
using Game.UI;
using Models.Models.Achievement;
using UnityEngine;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterDialogUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadSprites_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SkinCenterSceneModel skinCenterSceneModel;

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
		private struct _003CUnloadSprites_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SkinCenterSceneModel skinCenterSceneModel;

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

		private readonly IUpdater _modelUpdaters;

		private readonly IUpdater _viewUpdaters;

		private readonly IUpdater _sceneUpdater;

		public SkinCenterDialogUpdater(GlobalModel globalModel, INow now, GameObject objectEventView, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, IComponentInstantiateContent<SkinCenterItemView> skinCenterItemViewTemplate, IComponentInstantiateContent<SkinCenterColorView> colorViewTemplate, ClickableItemsModel<SkinCenterTab> clickableTabsModel, IRegisterDisposable registerDisposable, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, AchievementsModel achievementsModel, DebtPaidByClientModel debtPaidModel, SkinCenterShopPacksModel shopPacksModel, bool isBattlePassAvailable)
		{
		}

		[AsyncStateMachine(typeof(_003CLoadSprites_003Ed__4))]
		private Task LoadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, SkinCenterSceneModel skinCenterSceneModel)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUnloadSprites_003Ed__5))]
		private Task UnloadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, SkinCenterSceneModel skinCenterSceneModel)
		{
			return null;
		}

		public void Update()
		{
		}
	}
}
