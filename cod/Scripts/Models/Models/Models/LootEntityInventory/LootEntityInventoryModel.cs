using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;
using Models.Models.PrimitiveModel;

namespace Models.Models.LootEntityInventory
{
	public class LootEntityInventoryModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CPublicId_003Ek__BackingField;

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

		public IPrimitiveModel<long> PublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicId_003Ek__BackingField;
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

		public LootEntityInventoryModel(int id, LootEntityInventoryData data)
		{
		}
	}
}
