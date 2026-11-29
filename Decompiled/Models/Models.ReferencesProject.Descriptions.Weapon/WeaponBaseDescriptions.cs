using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Weapon;

public static class WeaponBaseDescriptions
{
	private static readonly Enum<WeaponBaseDescription> _enum;

	public static ReadOnlyEnum<WeaponBaseDescription> Enum => null;

	public static WeaponBaseDescription Mc10 { get; }

	public static WeaponBaseDescription Jp7 { get; }

	public static WeaponBaseDescription Dp9 { get; }

	public static WeaponBaseDescription Kl545 { get; }

	public static WeaponBaseDescription Cb45 { get; }

	public static WeaponBaseDescription Harris500 { get; }

	public static WeaponBaseDescription Rc556 { get; }

	public static WeaponBaseDescription Starh { get; }

	public static WeaponBaseDescription SrReaper { get; }

	public static WeaponBaseDescription Pdw90 { get; }

	public static WeaponBaseDescription ApScalar { get; }

	public static WeaponBaseDescription Ordr12 { get; }

	public static WeaponBaseDescription Lbr44 { get; }

	public static WeaponBaseDescription Tag12K { get; }

	public static WeaponBaseDescription Drm14 { get; }

	public static WeaponBaseDescription Lmg { get; }

	public static WeaponBaseDescription Vulture50 { get; }

	private static WeaponBaseDescription New(string id, IReadOnlyList<WeaponDescription> weapons)
	{
		return null;
	}
}
