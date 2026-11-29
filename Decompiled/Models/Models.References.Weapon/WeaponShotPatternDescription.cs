using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponShotPatternDescription : MyEnumItem
{
	public const int MaxPatternsPerShot = 8;

	public WeaponShotPattern[] Patterns { get; }

	public int Count { get; }

	public WeaponShotPatternDescription(string id, int index, WeaponShotPattern[] patterns)
		: base(null, 0)
	{
	}
}
