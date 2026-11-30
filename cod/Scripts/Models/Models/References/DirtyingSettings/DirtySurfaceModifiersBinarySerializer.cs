using Framework.Core.BinaryStream;

namespace Models.References.DirtyingSettings
{
	public static class DirtySurfaceModifiersBinarySerializer
	{
		public static void WriteDirtySurfaceModifiers(this IBinaryWriteStream stream0, DirtySurfaceModifiers value)
		{
		}

		public static bool TryReadDirtySurfaceModifiers(this IBinaryReadStream stream0, out DirtySurfaceModifiers value0)
		{
			value0 = null;
			return false;
		}
	}
}
