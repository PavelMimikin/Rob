using Framework.Replication.Enum;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Location;

[BinarySerializable]
public class LocationCharacterSlotsDescription : MyEnumItem
{
	public int SlotsCount { get; }

	public ReadOnlyEnum<BattleCharacterSlotDescription> Slots { get; }

	public LocationCharacterSlotsDescription(string id, int index, int slotsCount)
		: base(null, 0)
	{
	}
}
