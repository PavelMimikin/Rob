using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Inventory
{
	public class QuickSlotDescription : EnumItem
	{
		private static readonly Enum<QuickSlotDescription> _enum;

		[CompilerGenerated]
		private readonly bool _003CIsWeapon_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EquipSlotDescription _003CWeaponSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPocket_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PocketSlotDescription> _003CPocketSlotFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsInventory_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly QuickSlotDescription _003CWeapon0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly QuickSlotDescription _003CWeapon1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly QuickSlotDescription _003CPocket0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly QuickSlotDescription _003CPocket1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly QuickSlotDescription _003CPocket2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly QuickSlotDescription _003CPocket3_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly QuickSlotDescription _003CInventory_003Ek__BackingField;

		public static ReadOnlyEnum<QuickSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public bool IsWeapon
		{
			[CompilerGenerated]
			get
			{
				return _003CIsWeapon_003Ek__BackingField;
			}
		}

		public EquipSlotDescription WeaponSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSlot_003Ek__BackingField;
			}
		}

		public bool IsPocket
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPocket_003Ek__BackingField;
			}
		}

		public Func<PocketSlotDescription> PocketSlotFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPocketSlotFunc_003Ek__BackingField;
			}
		}

		public PocketSlotDescription PocketSlot
		{
			get
			{
				return null;
			}
		}

		public bool IsInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CIsInventory_003Ek__BackingField;
			}
		}

		public static QuickSlotDescription Weapon0
		{
			[CompilerGenerated]
			get
			{
				return _003CWeapon0_003Ek__BackingField;
			}
		}

		public static QuickSlotDescription Weapon1
		{
			[CompilerGenerated]
			get
			{
				return _003CWeapon1_003Ek__BackingField;
			}
		}

		public static QuickSlotDescription Pocket0
		{
			[CompilerGenerated]
			get
			{
				return _003CPocket0_003Ek__BackingField;
			}
		}

		public static QuickSlotDescription Pocket1
		{
			[CompilerGenerated]
			get
			{
				return _003CPocket1_003Ek__BackingField;
			}
		}

		public static QuickSlotDescription Pocket2
		{
			[CompilerGenerated]
			get
			{
				return _003CPocket2_003Ek__BackingField;
			}
		}

		public static QuickSlotDescription Pocket3
		{
			[CompilerGenerated]
			get
			{
				return _003CPocket3_003Ek__BackingField;
			}
		}

		public static QuickSlotDescription Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		private QuickSlotDescription(string id, EquipSlotDescription weaponSlot)
			: base(null, 0)
		{
		}

		private QuickSlotDescription(string id, Func<PocketSlotDescription> pocketSlotFunc)
			: base(null, 0)
		{
		}

		private QuickSlotDescription(string id)
			: base(null, 0)
		{
		}
	}
}
