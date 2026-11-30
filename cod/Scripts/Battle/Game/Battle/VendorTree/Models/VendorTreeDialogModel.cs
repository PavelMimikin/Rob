using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Game.Battle.DirtyCash;
using Game.Global.UI.Map;
using Game.Global.UI.Tooltip;
using Game.Shared.Models.Screens;
using Models.Models.Realm;
using Models.References.Inventory;
using Models.References.VendorTree;

namespace Game.Battle.VendorTree.Models
{
	public class VendorTreeDialogModel : ScreenModel
	{
		private Dictionary<InventoryItemDescription, int> _lockedNodesPriceItemsCount;

		[CompilerGenerated]
		private readonly DirtyCashModel _003CDirtyCashModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TooltipModel _003CTooltipModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapModel _003CMapModel_003Ek__BackingField;

		public ReadOnly.Dictionary<InventoryItemDescription, int> LockedNodesPriceItemsCount { get; private set; }

		public RealmVersion RealmVersion { get; set; }

		public VendorTreeNodeDescription SelectedNode { get; set; }

		public DirtyCashModel DirtyCashModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtyCashModel_003Ek__BackingField;
			}
		}

		public bool IsUnlockAvailable { get; set; }

		public bool IsLockedByRaid { get; set; }

		public bool NeedLoadItems { get; set; }

		public VendorTreeNodesModel NodesModel { get; set; }

		public TooltipModel TooltipModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTooltipModel_003Ek__BackingField;
			}
		}

		public MapModel MapModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapModel_003Ek__BackingField;
			}
		}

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
}
