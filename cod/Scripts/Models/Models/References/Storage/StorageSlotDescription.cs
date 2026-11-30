using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Storage
{
	[BinarySerializable]
	public class StorageSlotDescription : MyEnumItem
	{
		public StorageSlotDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
