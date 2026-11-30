using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Weapon
{
	public static class WeaponCharacterSpeedDescriptions
	{
		private static readonly Enum<WeaponCharacterSpeedDescription> _enum;

		[CompilerGenerated]
		private static readonly WeaponCharacterSpeedDescription _003CDefault_003Ek__BackingField;

		public static ReadOnlyEnum<WeaponCharacterSpeedDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static WeaponCharacterSpeedDescription Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static WeaponCharacterSpeedDescription New(string id, float sprintForwardSpeed, float sprintSideSpeed, float standForwardSpeed, float standSideSpeed, float standBackSpeed, float standAimedSpeed, float crouchSpeed, float crouchAimedSpeed, float surrenderedSpeed, float swimmingSpeed)
		{
			return null;
		}
	}
}
