using System.Runtime.CompilerServices;
using Models.References.Inventory;
using References.Attributes;

namespace Models.References.PoliceBadgeRepository
{
	[BinarySerializable]
	public class PoliceBadgeRepositoryConfig
	{
		[CompilerGenerated]
		private readonly InventoryItemType _003CAllowedItemType_003Ek__BackingField;

		public InventoryItemType AllowedItemType
		{
			[CompilerGenerated]
			get
			{
				return _003CAllowedItemType_003Ek__BackingField;
			}
		}

		public PoliceBadgeRepositoryConfig(InventoryItemType allowedItemType)
		{
		}
	}
}
