using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Weapon
{
	public static class WeaponShotPatternDescriptions
	{
		private static readonly Enum<WeaponShotPatternDescription> _enum;

		[CompilerGenerated]
		private static readonly WeaponShotPatternDescription _003CSingleShot_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly WeaponShotPatternDescription _003CHipShotgunShot_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly WeaponShotPatternDescription _003CAimedShotgunShot_003Ek__BackingField;

		public static ReadOnlyEnum<WeaponShotPatternDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static WeaponShotPatternDescription SingleShot
		{
			[CompilerGenerated]
			get
			{
				return _003CSingleShot_003Ek__BackingField;
			}
		}

		public static WeaponShotPatternDescription HipShotgunShot
		{
			[CompilerGenerated]
			get
			{
				return _003CHipShotgunShot_003Ek__BackingField;
			}
		}

		public static WeaponShotPatternDescription AimedShotgunShot
		{
			[CompilerGenerated]
			get
			{
				return _003CAimedShotgunShot_003Ek__BackingField;
			}
		}

		private static WeaponShotPatternDescription New(string id, params WeaponShotPattern[] patterns)
		{
			return null;
		}
	}
}
