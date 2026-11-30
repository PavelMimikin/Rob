using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.PersonalRepository
{
	[BinarySerializable]
	public class PersonalRepositoryConfig
	{
		[CompilerGenerated]
		private readonly InventoryItemType _003CAllowedItemType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBaseLinesCount_003Ek__BackingField;

		public InventoryItemType AllowedItemType
		{
			[CompilerGenerated]
			get
			{
				return _003CAllowedItemType_003Ek__BackingField;
			}
		}

		public int BaseLinesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CBaseLinesCount_003Ek__BackingField;
			}
		}

		public PersonalRepositoryConfig(InventoryItemType allowedItemType, int baseLinesCount)
		{
		}
	}
}
