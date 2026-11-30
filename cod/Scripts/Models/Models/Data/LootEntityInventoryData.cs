using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class LootEntityInventoryData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PublicIdData _003CPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryData _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealIdData _003CInventoryRevealId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDynamicLineCount_003Ek__BackingField;

		public IPrimitiveData<string> Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> ClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003CClanTag_003Ek__BackingField;
			}
		}

		public PublicIdData PublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicId_003Ek__BackingField;
			}
		}

		public InventoryData Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		public InventoryRevealIdData InventoryRevealId
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryRevealId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> DynamicLineCount
		{
			[CompilerGenerated]
			get
			{
				return _003CDynamicLineCount_003Ek__BackingField;
			}
		}
	}
}
