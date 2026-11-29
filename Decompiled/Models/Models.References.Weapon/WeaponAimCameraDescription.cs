using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponAimCameraDescription : MyEnumItem
{
	public TripodDescription Stand { get; }

	public TripodDescription Crouch { get; }

	public WeaponAimCameraDescription(string id, int index, TripodDescription stand, TripodDescription crouch)
		: base(null, 0)
	{
	}
}
