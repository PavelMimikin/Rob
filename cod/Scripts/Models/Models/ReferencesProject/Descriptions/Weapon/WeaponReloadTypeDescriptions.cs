using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Weapon
{
	public static class WeaponReloadTypeDescriptions
	{
		private static readonly Enum<WeaponReloadTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly WeaponReloadTypeDescription _003CShotgunType_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly WeaponReloadTypeDescription _003CMagazineType_003Ek__BackingField;

		public static ReadOnlyEnum<WeaponReloadTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static WeaponReloadTypeDescription ShotgunType
		{
			[CompilerGenerated]
			get
			{
				return _003CShotgunType_003Ek__BackingField;
			}
		}

		public static WeaponReloadTypeDescription MagazineType
		{
			[CompilerGenerated]
			get
			{
				return _003CMagazineType_003Ek__BackingField;
			}
		}

		private static WeaponReloadTypeDescription New(string id, bool isReloadingBySingleBullet, bool canFinishReloadOnInterrupt, bool isReloadInterruptedByShot)
		{
			return null;
		}
	}
}
