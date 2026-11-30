using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.Container
{
	[BinarySerializable]
	public class ContainerTypeDescription : EnumItem
	{
		public ContainerTypeDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
