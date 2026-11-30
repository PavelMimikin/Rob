using System.Runtime.CompilerServices;
using Models.Data.VehicleLoot;
using Models.Models.CargoInventory;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.Models.PrimitiveModel;

namespace Models.Models.VehicleLootEntityInventory
{
	public class VehicleLootEntityInventoryModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IInventoryModel _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealIdModel _003CInventoryRevealIdModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryModel _003CCargoInventoryModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003COwnerNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003COwnerClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CPublicId_003Ek__BackingField;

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

		public CargoInventoryModel CargoInventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> OwnerNickname
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerNickname_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<string> OwnerClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerClanTag_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> PublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicId_003Ek__BackingField;
			}
		}

		public VehicleLootEntityInventoryModel(int id, VehicleLootEntityInventoryData data)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}
	}
}
