using Tripolygon.UModelerX.Runtime.MessagePack.Formatters;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity
{
	public sealed class Vector2Formatter : IMessagePackFormatter<Vector2>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, Vector2 value, IFormatterResolver formatterResolver)
		{
			return 0;
		}

		public Vector2 Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			readSize = default(int);
			return default(Vector2);
		}
	}
}
