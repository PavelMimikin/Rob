using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Models.Data.FurnitureLoot
{
	public class FurnitureLootEntityInventoryData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, InventoryData> _003CInventoryPages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, CargoInventoryData> _003CCargoInventoryPages_003Ek__BackingField;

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

		public DictionaryData<int, InventoryData> InventoryPages
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryPages_003Ek__BackingField;
			}
		}

		public DictionaryData<int, CargoInventoryData> CargoInventoryPages
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryPages_003Ek__BackingField;
			}
		}
	}
}
