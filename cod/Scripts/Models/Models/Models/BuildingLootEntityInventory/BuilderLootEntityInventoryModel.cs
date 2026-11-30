using System.Runtime.CompilerServices;
using Models.Data.Settlement.Loot;
using Models.Models.CargoInventoryPages;
using Models.Models.InventoryPages;
using Models.Models.PrimitiveModel;
using Models.References.BuilderLoot;

namespace Models.Models.BuildingLootEntityInventory
{
	public class BuilderLootEntityInventoryModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuilderLootDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryPagesModel _003CInventoryPagesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryPagesModel _003CCargoInventoryPagesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CStartEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003COwnerNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<string> _003COwnerClanTag_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public BuilderLootDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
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

		public IPrimitiveModel<int> StartEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CStartEntityId_003Ek__BackingField;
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

		public BuilderLootEntityInventoryModel(int id, BuilderLootEntityInventoryData data)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}
	}
}
