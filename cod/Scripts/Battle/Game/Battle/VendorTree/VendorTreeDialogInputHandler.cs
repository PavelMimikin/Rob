using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Battle.VendorTree.Models;
using Game.Battle.VendorTree.Views;
using Game.Global;
using Game.Shared.Models;
using Game.UI;
using Models.Models.UnlockedVendorTreeNodes;
using Models.References.VendorTree;
using Network.Connection;

namespace Game.Battle.VendorTree
{
	public class VendorTreeDialogInputHandler : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnUnlockButtonClick_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public VendorTreeDialogInputHandler _003C_003E4__this;

			private VendorTreeNodeDescription _003Cnode_003E5__2;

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

		private readonly VendorTreeDialogModel _model;

		private readonly GlobalModel _globalModel;

		private readonly BattleUISoundModel _battleUiSoundModel;

		private readonly IRoomConnection _roomConnection;

		private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes;

		private readonly LocalizationKeys _localizationKeys;

		private readonly VendorTreeTooltipView _tooltipView;

		private readonly IUpdater _updaters;

		private bool _isInProgress;

		public VendorTreeDialogInputHandler(VendorTreeDialogModel model, GlobalModel globalModel, BattleUISoundModel battleUiSoundModel, IRoomConnection roomConnection, UnlockedVendorTreeNodesModel unlockedVendorTreeNodes, InputActions inputActions, ClickableItemsModel<VendorTreeNodeDescription> clickableItemsModel, LocalizationKeys localizationKeys, VendorTreeDialogView view, VendorTreeTooltipView tooltipView)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003COnUnlockButtonClick_003Ed__11))]
		private void OnUnlockButtonClick()
		{
		}

		private void ApplyCashPriceDelta(VendorTreeNodeDescription node)
		{
		}

		private void OnNodeClick(VendorTreeNodeDescription description)
		{
		}

		private void OnBackgroundClick()
		{
		}

		private void OnBackClicked()
		{
		}

		private void CloseDialog()
		{
		}
	}
}
