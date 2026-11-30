using Framework.Core.BinaryStream;

namespace Models.References.Utils
{
	public static class CurveBinarySerializer
	{
		public static void WriteCurve(this IBinaryWriteStream stream0, Curve value)
		{
		}

		public static bool TryReadCurve(this IBinaryReadStream stream0, out Curve value0)
		{
			value0 = null;
			return false;
		}
	}
}
