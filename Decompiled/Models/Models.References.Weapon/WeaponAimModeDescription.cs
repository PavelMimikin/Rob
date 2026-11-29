using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponAimModeDescription : MyEnumItem
{
	public Func<WeaponAimCameraDescription> CameraFunc { get; }

	public WeaponAimCameraDescription Camera => null;

	public WeaponShotPositionDescription ShotPosition { get; }

	public WeaponAimModeDescription(string id, int index, Func<WeaponAimCameraDescription> cameraFunc, WeaponShotPositionDescription shotPosition)
		: base(null, 0)
	{
	}
}
