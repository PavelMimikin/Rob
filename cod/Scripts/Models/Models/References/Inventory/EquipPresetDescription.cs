using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Models.References.Inventory
{
	public class EquipPresetDescription
	{
		public static readonly List<EquipPresetDescription> Items;

		[CompilerGenerated]
		private readonly InventoryItemDescription _003CBackpack_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryItemDescription _003CVest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryItemDescription _003CBelt_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> _003CPockets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<InventoryItemWithAmount> _003CInventoryItems_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipPresetDescription _003CDevelopStartEquip_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipPresetDescription _003CRespawnEquip_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipPresetDescription _003CPlaytestStartEquip_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipPresetDescription _003CPlaytestRespawnEquip_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipPresetDescription _003CProductionStartEquip_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipPresetDescription _003CProductionRespawnEquip_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipPresetDescription _003CPerformanceStartEquip_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly EquipPresetDescription _003CPerformanceRespawnEquip_003Ek__BackingField;

		public InventoryItemDescription Backpack
		{
			[CompilerGenerated]
			get
			{
				return _003CBackpack_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Vest
		{
			[CompilerGenerated]
			get
			{
				return _003CVest_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Belt
		{
			[CompilerGenerated]
			get
			{
				return _003CBelt_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> Pockets
		{
			[CompilerGenerated]
			get
			{
				return _003CPockets_003Ek__BackingField;
			}
		}

		public IReadOnlyList<InventoryItemWithAmount> InventoryItems
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItems_003Ek__BackingField;
			}
		}

		public static EquipPresetDescription DevelopStartEquip
		{
			[CompilerGenerated]
			get
			{
				return _003CDevelopStartEquip_003Ek__BackingField;
			}
		}

		public static EquipPresetDescription RespawnEquip
		{
			[CompilerGenerated]
			get
			{
				return _003CRespawnEquip_003Ek__BackingField;
			}
		}

		public static EquipPresetDescription PlaytestStartEquip
		{
			[CompilerGenerated]
			get
			{
				return _003CPlaytestStartEquip_003Ek__BackingField;
			}
		}

		public static EquipPresetDescription PlaytestRespawnEquip
		{
			[CompilerGenerated]
			get
			{
				return _003CPlaytestRespawnEquip_003Ek__BackingField;
			}
		}

		public static EquipPresetDescription ProductionStartEquip
		{
			[CompilerGenerated]
			get
			{
				return _003CProductionStartEquip_003Ek__BackingField;
			}
		}

		public static EquipPresetDescription ProductionRespawnEquip
		{
			[CompilerGenerated]
			get
			{
				return _003CProductionRespawnEquip_003Ek__BackingField;
			}
		}

		public static EquipPresetDescription PerformanceStartEquip
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceStartEquip_003Ek__BackingField;
			}
		}

		public static EquipPresetDescription PerformanceRespawnEquip
		{
			[CompilerGenerated]
			get
			{
				return _003CPerformanceRespawnEquip_003Ek__BackingField;
			}
		}

		private EquipPresetDescription(InventoryItemDescription backpack, InventoryItemDescription vest, InventoryItemDescription belt, IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> pockets, IReadOnlyList<InventoryItemWithAmount> inventoryItems)
		{
		}
	}
}
