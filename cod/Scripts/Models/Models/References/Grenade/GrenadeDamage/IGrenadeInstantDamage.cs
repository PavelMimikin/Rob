using References.Attributes;

namespace Models.References.Grenade.GrenadeDamage
{
	[BinarySerializable]
	public interface IGrenadeInstantDamage
	{
		float MaxRange { get; }

		int Calculate(float range);
	}
}
