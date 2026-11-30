using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.InventoryModel;

namespace Models.Models.BuyerEntityInventory
{
	public class BuyerEntityInventoryModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryModel _003CInventory_003Ek__BackingField;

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

		public BuyerEntityInventoryModel(int id, BuyerEntityInventoryData data)
		{
		}
	}
}
