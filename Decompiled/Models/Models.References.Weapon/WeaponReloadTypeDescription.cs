using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponReloadTypeDescription : MyEnumItem
{
	public bool IsReloadingBySingleBullet { get; }

	public bool CanFinishReloadOnInterrupt { get; }

	public bool IsReloadInterruptedByShot { get; }

	public WeaponReloadTypeDescription(string id, int index, bool isReloadingBySingleBullet, bool canFinishReloadOnInterrupt, bool isReloadInterruptedByShot)
		: base(null, 0)
	{
	}
}
