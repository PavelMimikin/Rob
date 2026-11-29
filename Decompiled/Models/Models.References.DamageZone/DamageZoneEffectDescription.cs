using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.DamageZone;

[BinarySerializable]
public class DamageZoneEffectDescription : MyEnumItem
{
	public bool HasDamage => false;

	public int Damage { get; }

	public long DamagePeriod { get; }

	public bool HasVelocityModifier => false;

	public float VelocityModifier { get; }

	public bool IsBlockSprint { get; }

	public bool IsBlockJump { get; }

	public DamageZoneEffectDescription(string id, int index, int damage, long damagePeriod, float velocityModifier, bool isBlockSprint, bool isBlockJump)
		: base(null, 0)
	{
	}
}
