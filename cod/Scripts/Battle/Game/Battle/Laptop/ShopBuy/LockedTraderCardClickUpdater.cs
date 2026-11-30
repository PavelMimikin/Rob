using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.DirtyCash;
using Game.Battle.Inventory;
using Game.Battle.VendorTree.Models;
using Game.Common;
using Game.Global;
using Game.Global.Inventory;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.UI.Tooltip;
using Models.Models.Realm;
using Models.Models.RegionUserSettlement;
using Models.References;
using Models.References.Inventory;
using Models.References.VendorTree;
using Network.Connection;
using UI;

namespace Game.Battle.Laptop.ShopBuy
{
	public class LockedTraderCardClickUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUnlock_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public LockedTraderCardClickUpdater _003C_003E4__this;

			public VendorTreeNodeDescription node;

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

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly InventoryModels _inventoryModels;

		private readonly VendorTreeDialogModel _vendorTreeDialogModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly TooltipModel _tooltipModel;

		private readonly IRoomConnection _roomConnection;

		private readonly InputActions _inputActions;

		private readonly DirtyCashModel _dirtyCashModel;

		private readonly RegionUserSettlementModel _settlementModel;

		private readonly BattleModeDescription _battleMode;

		private readonly INow _now;

		private readonly InventoryItemViewDescriptions _itemViewDescriptions;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly LocalizationKeys _localizationKeys;

		private readonly Text<int> _lockOnLocationHint;

		private readonly Text<Money> _unlockDescription;

		private readonly Text<Money> _unlockButton;

		private readonly LaptopViewDescriptions.UnlockCardIconDescription _unlockIcon;

		private readonly RealmVersion _realmVersion;

		private bool _isDisposed;

		private bool _isUnlockInProgress;

		public LockedTraderCardClickUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, IRoomConnection roomConnection, InputActions inputActions, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void CloseTooltip()
		{
		}

		private void OnLockedCardClick(TraderItemMoveContext context, TraderCardState state)
		{
		}

		private void OpenUnlockDialog(VendorTreeNodeDescription node, InventoryItemDescription item)
		{
		}

		private void OnUnlockConfirmed(VendorTreeNodeDescription node)
		{
		}

		private bool CanConfirmUnlock(VendorTreeNodeDescription node)
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CUnlock_003Ed__29))]
		private void Unlock(VendorTreeNodeDescription node)
		{
		}
	}
}
