using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Weapon;

public class WeaponReloadStateDescription : EnumItem
{
	private static readonly Enum<WeaponReloadStateDescription> _enum;

	public static ReadOnlyEnum<WeaponReloadStateDescription> Enum => null;

	public static WeaponReloadStateDescription Precast { get; }

	public static WeaponReloadStateDescription Cast { get; }

	private WeaponReloadStateDescription(string id)
		: base(null, 0)
	{
	}
}
