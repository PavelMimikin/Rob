using Framework.Replication.Enum;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Weapon;

public static class WeaponCharacterSpeedDescriptions
{
	private static readonly Enum<WeaponCharacterSpeedDescription> _enum;

	public static ReadOnlyEnum<WeaponCharacterSpeedDescription> Enum => null;

	public static WeaponCharacterSpeedDescription Default { get; }

	private static WeaponCharacterSpeedDescription New(string id, float sprintForwardSpeed, float sprintSideSpeed, float standForwardSpeed, float standSideSpeed, float standBackSpeed, float standAimedSpeed, float crouchSpeed, float crouchAimedSpeed, float surrenderedSpeed, float swimmingSpeed)
	{
		return null;
	}
}
