using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BattlePass
{
	[BinarySerializable]
	public class BattlePassRandomItemDescription : MyEnumItem
	{
		public BattlePassRandomItemDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
