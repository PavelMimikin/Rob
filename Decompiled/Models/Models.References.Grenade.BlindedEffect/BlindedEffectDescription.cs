using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Grenade.BlindedEffect;

public class BlindedEffectDescription : EnumItem
{
	private static readonly Enum<BlindedEffectDescription> _enum;

	public static ReadOnlyEnum<BlindedEffectDescription> Enum => null;

	public float Radius { get; }

	public static BlindedEffectDescription Blind0 { get; }

	public static BlindedEffectDescription Blind1 { get; }

	public static BlindedEffectDescription GetBlindedEffect(float radius)
	{
		return null;
	}

	private BlindedEffectDescription(string id, float radius)
		: base(null, 0)
	{
	}
}
