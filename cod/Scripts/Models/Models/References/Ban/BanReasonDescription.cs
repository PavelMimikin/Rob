using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.Ban
{
	[BinarySerializable]
	public class BanReasonDescription : EnumItem
	{
		public BanReasonDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
