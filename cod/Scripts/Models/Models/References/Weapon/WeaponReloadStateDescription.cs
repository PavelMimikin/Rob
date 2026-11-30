using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Weapon
{
	public class WeaponReloadStateDescription : EnumItem
	{
		private static readonly Enum<WeaponReloadStateDescription> _enum;

		[CompilerGenerated]
		private static readonly WeaponReloadStateDescription _003CPrecast_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly WeaponReloadStateDescription _003CCast_003Ek__BackingField;

		public static ReadOnlyEnum<WeaponReloadStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static WeaponReloadStateDescription Precast
		{
			[CompilerGenerated]
			get
			{
				return _003CPrecast_003Ek__BackingField;
			}
		}

		public static WeaponReloadStateDescription Cast
		{
			[CompilerGenerated]
			get
			{
				return _003CCast_003Ek__BackingField;
			}
		}

		private WeaponReloadStateDescription(string id)
			: base(null, 0)
		{
		}
	}
}
