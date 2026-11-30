using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.SettlementBuilding
{
	[BinarySerializable]
	public class SettlementBuildingDescription : MyEnumItem
	{
		public SettlementBuildingDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
