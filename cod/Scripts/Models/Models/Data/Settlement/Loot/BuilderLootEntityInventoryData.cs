using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Models.References.BuilderLoot;

namespace Models.Data.Settlement.Loot
{
	public class BuilderLootEntityInventoryData : CompositeData
	{
		[CompilerGenerated]
		private readonly BuilderLootDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, InventoryData> _003CInventoryPages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<int, CargoInventoryData> _003CCargoInventoryPages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CStartEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerClanTag_003Ek__BackingField;

		public BuilderLootDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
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

		public IPrimitiveData<int> StartEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CStartEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> OwnerNickname
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerNickname_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> OwnerClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerClanTag_003Ek__BackingField;
			}
		}

		public BuilderLootEntityInventoryData(BuilderLootDescription description)
		{
		}

		public BuilderLootEntityInventoryData(BuilderLootDescription description, DictionaryData<int, InventoryData> inventoryPages, DictionaryData<int, CargoInventoryData> cargoInventoryPages, IPrimitiveData<string> ownerNickname, IPrimitiveData<string> ownerClanTag)
		{
		}
	}
}
