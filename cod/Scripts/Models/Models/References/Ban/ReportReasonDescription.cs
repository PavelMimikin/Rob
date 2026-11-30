using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Ban
{
	[BinarySerializable]
	public class ReportReasonDescription : MyEnumItem
	{
		public ReportReasonDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
