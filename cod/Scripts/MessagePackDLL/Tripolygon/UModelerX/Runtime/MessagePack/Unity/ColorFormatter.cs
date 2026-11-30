using Tripolygon.UModelerX.Runtime.MessagePack.Formatters;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity
{
	public sealed class ColorFormatter : IMessagePackFormatter<Color>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, Color value, IFormatterResolver formatterResolver)
		{
			return 0;
		}

		public Color Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			readSize = default(int);
			return default(Color);
		}
	}
}
