using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.AmmoModel;
using Models.Models.CumulativePointsModel;
using Models.Models.DurabilityModel;
using Models.Models.InventoryItemModel;
using Models.Models.InventorySlotModel;
using Models.Models.InventoryStackModel;
using Models.References.Inventory;

namespace Game.Battle.CollectionDialog
{
	public class CollectionInventorySlotModel : IInventorySlotModel
	{
		[CompilerGenerated]
		private readonly InventorySlotDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryItemModel _003CItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryStackModel _003CStackModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IAmmoModel _003CAmmoModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDurabilityModel _003CDurabilityModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICumulativePointsModel _003CCumulativePointsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollectionInventoryStackModel _003CCollectionStackModel_003Ek__BackingField;

		public InventorySlotDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IInventoryItemModel ItemModel
		{
			[CompilerGenerated]
			get
			{
				return _003CItemModel_003Ek__BackingField;
			}
		}

		public IInventoryStackModel StackModel
		{
			[CompilerGenerated]
			get
			{
				return _003CStackModel_003Ek__BackingField;
			}
		}

		public IAmmoModel AmmoModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAmmoModel_003Ek__BackingField;
			}
		}

		public IDurabilityModel DurabilityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDurabilityModel_003Ek__BackingField;
			}
		}

		public ICumulativePointsModel CumulativePointsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativePointsModel_003Ek__BackingField;
			}
		}

		public CollectionInventoryStackModel CollectionStackModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionStackModel_003Ek__BackingField;
			}
		}

		public CollectionInventorySlotModel(InventorySlotData data, InventorySlotDescription description)
		{
		}

		public void Set(InventoryItemDescription item, int count, int ammo, int durability, int cumulativePoints)
		{
		}

		public void Unset()
		{
		}
	}
}
