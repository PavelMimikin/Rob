using Framework.Core.BinaryStream;

namespace Models.References.Grenade.GrenadeDamage
{
	public static class IGrenadeInstantDamageBinarySerializer
	{
		public static void WriteIGrenadeInstantDamage(this IBinaryWriteStream stream, IGrenadeInstantDamage value)
		{
		}

		public static bool TryReadIGrenadeInstantDamage(this IBinaryReadStream stream, out IGrenadeInstantDamage value)
		{
			value = null;
			return false;
		}
	}
}
