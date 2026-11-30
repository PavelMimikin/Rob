using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BattlePartyMode
{
	[BinarySerializable]
	public class BattlePartyModeDescription : MyEnumItem
	{
		public BattlePartyModeDescription(string id, int index)
			: base(null, 0)
		{
		}
	}
}
