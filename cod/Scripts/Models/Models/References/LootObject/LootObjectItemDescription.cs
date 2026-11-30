using System;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using Models.References.Achievement;
using Models.References.GrandHeist;
using Models.References.Inventory;
using Models.References.LootObject.Generated;
using References.Attributes;

namespace Models.References.LootObject
{
	[BinarySerializable]
	public class LootObjectItemDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CItemDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDurability_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTakeTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LootObjectCollidersDescription> _003CLootObjectCollidersFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CCostItemDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<GrandHeistDescription> _003CGrandHeistDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<AchievementDescription> _003CStealingAchievementDescriptionFunc_003Ek__BackingField;

		public Func<InventoryItemDescription> ItemDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemDescriptionFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription ItemDescription
		{
			get
			{
				return null;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _003CCount_003Ek__BackingField;
			}
		}

		public int Ammo
		{
			get
			{
				return 0;
			}
		}

		public int Durability
		{
			[CompilerGenerated]
			get
			{
				return _003CDurability_003Ek__BackingField;
			}
		}

		public int TakeTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeTime_003Ek__BackingField;
			}
		}

		public Func<LootObjectCollidersDescription> LootObjectCollidersFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CLootObjectCollidersFunc_003Ek__BackingField;
			}
		}

		public LootObjectCollidersDescription LootObjectColliders
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> CostItemDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCostItemDescriptionFunc_003Ek__BackingField;
			}
		}

		public InventoryItemDescription CostItemDescription
		{
			get
			{
				return null;
			}
		}

		public Func<GrandHeistDescription> GrandHeistDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CGrandHeistDescriptionFunc_003Ek__BackingField;
			}
		}

		public GrandHeistDescription GrandHeistDescription
		{
			get
			{
				return null;
			}
		}

		public Func<AchievementDescription> StealingAchievementDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CStealingAchievementDescriptionFunc_003Ek__BackingField;
			}
		}

		public AchievementDescription AchievementDescription
		{
			get
			{
				return null;
			}
		}

		public LootObjectItemDescription(string id, int index, Func<InventoryItemDescription> itemDescriptionFunc, int count, int durability, int takeTime, Func<LootObjectCollidersDescription> lootObjectCollidersFunc, Func<InventoryItemDescription> costItemDescriptionFunc, Func<GrandHeistDescription> grandHeistDescriptionFunc, Func<AchievementDescription> stealingAchievementDescriptionFunc)
			: base(null, 0)
		{
		}
	}
}
