using Framework.Replication.Enum;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Weapon;

public static class WeaponShotPatternDescriptions
{
	private static readonly Enum<WeaponShotPatternDescription> _enum;

	public static ReadOnlyEnum<WeaponShotPatternDescription> Enum => null;

	public static WeaponShotPatternDescription SingleShot { get; }

	public static WeaponShotPatternDescription HipShotgunShot { get; }

	public static WeaponShotPatternDescription AimedShotgunShot { get; }

	private static WeaponShotPatternDescription New(string id, params WeaponShotPattern[] patterns)
	{
		return null;
	}
}
