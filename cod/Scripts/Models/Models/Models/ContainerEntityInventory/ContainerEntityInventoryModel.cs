using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;

namespace Models.Models.ContainerEntityInventory
{
	public class ContainerEntityInventoryModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryModel _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealIdModel _003CInventoryRevealIdModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public IInventoryModel Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		public InventoryRevealIdModel InventoryRevealIdModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryRevealIdModel_003Ek__BackingField;
			}
		}

		public ContainerEntityInventoryModel(int id, ContainerEntityInventoryData data)
		{
		}
	}
}
