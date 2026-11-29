using Framework.Replication.Enum;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Weapon;

public static class WeaponReloadTypeDescriptions
{
	private static readonly Enum<WeaponReloadTypeDescription> _enum;

	public static ReadOnlyEnum<WeaponReloadTypeDescription> Enum => null;

	public static WeaponReloadTypeDescription ShotgunType { get; }

	public static WeaponReloadTypeDescription MagazineType { get; }

	private static WeaponReloadTypeDescription New(string id, bool isReloadingBySingleBullet, bool canFinishReloadOnInterrupt, bool isReloadInterruptedByShot)
	{
		return null;
	}
}
