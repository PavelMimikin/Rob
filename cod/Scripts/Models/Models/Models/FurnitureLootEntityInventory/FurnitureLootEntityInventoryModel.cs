using System.Runtime.CompilerServices;
using Models.Data.FurnitureLoot;
using Models.Models.CargoInventoryPages;
using Models.Models.InventoryPages;
using Models.Models.PrimitiveModel;

namespace Models.Models.FurnitureLootEntityInventory
{
	public class FurnitureLootEntityInventoryModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryPagesModel _003CInventoryPagesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryPagesModel _003CCargoInventoryPagesModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> ClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003CClanTag_003Ek__BackingField;
			}
		}

		public InventoryPagesModel InventoryPagesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryPagesModel_003Ek__BackingField;
			}
		}

		public CargoInventoryPagesModel CargoInventoryPagesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryPagesModel_003Ek__BackingField;
			}
		}

		public FurnitureLootEntityInventoryModel(int id, FurnitureLootEntityInventoryData data)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}
	}
}
