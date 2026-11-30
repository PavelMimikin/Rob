using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.DurabilityModel;
using Models.Models.InventoryItemModel;
using Models.References.Inventory;

namespace Models.Models.EquipSlotModel
{
	public class EquipSlotModel : IEquipSlotModel
	{
		[CompilerGenerated]
		private readonly EquipSlotDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryItemModel _003CItemModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDurabilityModel _003CDurabilityModel_003Ek__BackingField;

		public EquipSlotDescription Description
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

		public IDurabilityModel DurabilityModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDurabilityModel_003Ek__BackingField;
			}
		}

		public bool IsBroken
		{
			get
			{
				return false;
			}
		}

		public EquipSlotModel(EquipSlotData data, EquipSlotDescription description)
		{
		}
	}
}
