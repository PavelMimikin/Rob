using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.VendorTree.Models;
using Game.Common;
using Game.Global;
using Game.Global.UI.Tooltip;
using UnityEngine.InputSystem;

namespace Game.Battle.VendorTree
{
	public class VendorTreeInfoPanelUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public VendorTreeInfoPanelUpdater(VendorTreeDialogModel model, GlobalModel globalModel, BattleModel battleModel, VendorTreeViewContext viewContext, ItemTooltipView tooltipView, InputAction splitOnDrop, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, IRegisterDisposable disposable, bool needUpdatePosition)
		{
		}

		public void Update()
		{
		}
	}
}
