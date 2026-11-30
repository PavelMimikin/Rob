using Framework.Core.BinaryStream;

namespace Models.References.Grenade.GrenadeDamage
{
	public static class GrenadeInstantDamageBinarySerializer
	{
		public static void WriteGrenadeInstantDamage(this IBinaryWriteStream stream0, GrenadeInstantDamage value)
		{
		}

		public static bool TryReadGrenadeInstantDamage(this IBinaryReadStream stream0, out GrenadeInstantDamage value0)
		{
			value0 = null;
			return false;
		}
	}
}
