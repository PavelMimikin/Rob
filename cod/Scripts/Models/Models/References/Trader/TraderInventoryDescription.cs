using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Battle;
using Models.References.Inventory;
using Models.References.Realm;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Trader
{
	[BinarySerializable]
	public class TraderInventoryDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CBuyPriceModifier_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsVendorTreeLocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<InventoryItemDescription>> _003CItemsWithoutTierLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<TierDescription, IReadOnlyList<InventoryItemDescription>>> _003CItemsListsByTiersLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<HashSet<PlayerRoleDescription>> _003CRequiredPlayerRolesLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<InventoryItemDescription>> _003CAllItemsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<InventoryItemDescription, TierDescription>> _003CItemToTierLazy_003Ek__BackingField;

		public float BuyPriceModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyPriceModifier_003Ek__BackingField;
			}
		}

		public bool IsVendorTreeLocked
		{
			[CompilerGenerated]
			get
			{
				return _003CIsVendorTreeLocked_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<InventoryItemDescription>> ItemsWithoutTierLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CItemsWithoutTierLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<InventoryItemDescription> ItemsWithoutTier
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyDictionary<TierDescription, IReadOnlyList<InventoryItemDescription>>> ItemsListsByTiersLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CItemsListsByTiersLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<TierDescription, IReadOnlyList<InventoryItemDescription>> ItemsListsByTiers
		{
			get
			{
				return null;
			}
		}

		public Lazy<HashSet<PlayerRoleDescription>> RequiredPlayerRolesLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiredPlayerRolesLazy_003Ek__BackingField;
			}
		}

		public HashSet<PlayerRoleDescription> RequiredPlayerRoles
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<InventoryItemDescription>> AllItemsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CAllItemsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<InventoryItemDescription> AllItems
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyDictionary<InventoryItemDescription, TierDescription>> ItemToTierLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CItemToTierLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<InventoryItemDescription, TierDescription> ItemToTier
		{
			get
			{
				return null;
			}
		}

		public bool IsCategoryTrader
		{
			get
			{
				return false;
			}
		}

		public TraderInventoryDescription(string id, int index, float buyPriceModifier, bool isVendorTreeLocked, Lazy<IReadOnlyList<InventoryItemDescription>> itemsWithoutTierLazy, Lazy<IReadOnlyDictionary<TierDescription, IReadOnlyList<InventoryItemDescription>>> itemsListsByTiersLazy, Lazy<HashSet<PlayerRoleDescription>> requiredPlayerRolesLazy)
			: base(null, 0)
		{
		}
	}
}
