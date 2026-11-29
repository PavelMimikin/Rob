using System.Collections.Generic;
using Framework.Core.Collections;
using Game.Battle.DirtyCash;
using Game.Global.UI.Map;
using Game.Global.UI.Tooltip;
using Game.Shared.Models.Screens;
using Models.Models.Realm;
using Models.References.Inventory;
using Models.References.VendorTree;

namespace Game.Battle.VendorTree.Models;

public class VendorTreeDialogModel : ScreenModel
{
	private Dictionary<InventoryItemDescription, int> _lockedNodesPriceItemsCount;

	public ReadOnly.Dictionary<InventoryItemDescription, int> LockedNodesPriceItemsCount { get; private set; }

	public RealmVersion RealmVersion { get; set; }

	public VendorTreeNodeDescription SelectedNode { get; set; }

	public DirtyCashModel DirtyCashModel { get; }

	public bool IsUnlockAvailable { get; set; }

	public bool IsLockedByRaid { get; set; }

	public bool NeedLoadItems { get; set; }

	public VendorTreeNodesModel NodesModel { get; set; }

	public TooltipModel TooltipModel { get; }

	public MapModel MapModel { get; }

	public void SetLockedNodesPriceItemsCount(Dictionary<InventoryItemDescription, int> items)
	{
	}

	public void SetLockedNodesPriceItemsCount(ReadOnly.Dictionary<InventoryItemDescription, int> items)
	{
	}

	public void Open()
	{
	}

	public void Open(VendorTreeNodeDescription selectedNode)
	{
	}
}
