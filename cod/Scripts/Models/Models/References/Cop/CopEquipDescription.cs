using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.Cop
{
	[BinarySerializable]
	public class CopEquipDescription
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CPrimaryWeaponFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CSecondaryWeaponFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CBackpackFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CVestFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CBeltFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<InventoryItemWithAmount> _003CInventoryItems_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount>> _003CPocketItemsLazy_003Ek__BackingField;

		public Func<InventoryItemDescription> PrimaryWeaponFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPrimaryWeaponFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription PrimaryWeapon
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> SecondaryWeaponFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSecondaryWeaponFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription SecondaryWeapon
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> BackpackFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBackpackFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Backpack
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> VestFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CVestFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Vest
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> BeltFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBeltFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription Belt
		{
			get
			{
				return null;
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

		public Lazy<IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount>> PocketItemsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CPocketItemsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> PocketItems
		{
			get
			{
				return null;
			}
		}

		public CopEquipDescription(Func<InventoryItemDescription> primaryWeaponFunc, Func<InventoryItemDescription> secondaryWeaponFunc, Func<InventoryItemDescription> backpackFunc, Func<InventoryItemDescription> vestFunc, Func<InventoryItemDescription> beltFunc, IReadOnlyList<InventoryItemWithAmount> inventoryItems, Lazy<IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount>> pocketItemsLazy)
		{
		}

		public static CopEquipDescription New(InventoryItemDescription primaryWeapon, InventoryItemDescription secondaryWeapon, InventoryItemDescription backpack, InventoryItemDescription vest, InventoryItemDescription belt, IReadOnlyList<InventoryItemWithAmount> inventoryItems, IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> pocketItems)
		{
			return null;
		}
	}
}
