using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponSpreadDescription : MyEnumItem
{
	public WeaponSpread Value { get; }

	public WeaponSpreadDescription(string id, int index, WeaponSpread value)
		: base(null, 0)
	{
	}
}
