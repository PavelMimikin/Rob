using Models.References.Character;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponCharacterSpeedDescription : MyEnumItem
{
	public CharacterSpeed Value { get; }

	public WeaponCharacterSpeedDescription(string id, int index, CharacterSpeed value)
		: base(null, 0)
	{
	}
}
