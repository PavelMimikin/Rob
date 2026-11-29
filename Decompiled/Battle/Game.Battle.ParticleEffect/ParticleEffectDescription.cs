using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Battle.ParticleEffect;

public class ParticleEffectDescription : EnumItem
{
	private static readonly Enum<ParticleEffectDescription> _enum;

	public static ReadOnlyEnum<ParticleEffectDescription> Enum => null;

	public static ParticleEffectDescription DesertSandSmall { get; }

	public static ParticleEffectDescription DesertSandMiddle { get; }

	public static ParticleEffectDescription DesertSandBig { get; }

	public static ParticleEffectDescription DesertSandLedgesBig { get; }

	public static ParticleEffectDescription DesertSandLedgeFallingBig { get; }

	private ParticleEffectDescription(string id)
		: base(null, 0)
	{
	}
}
