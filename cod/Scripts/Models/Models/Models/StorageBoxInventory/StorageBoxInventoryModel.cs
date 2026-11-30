using System.Runtime.CompilerServices;
using Models.Data.Settlement.Storage;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.References.Storage;

namespace Models.Models.StorageBoxInventory
{
	public class StorageBoxInventoryModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryModel _003CInventoryModel_003Ek__BackingField;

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

		public IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryModel_003Ek__BackingField;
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

		public StorageBoxInventoryModel(int id, StorageBoxInventoryData data, StorageDescription storageDescription)
		{
		}
	}
}
