using Tripolygon.UModelerX.Runtime.MessagePack.Formatters;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity
{
	public sealed class GradientColorKeyFormatter : IMessagePackFormatter<GradientColorKey>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, GradientColorKey value, IFormatterResolver formatterResolver)
		{
			return 0;
		}

		public GradientColorKey Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			readSize = default(int);
			return default(GradientColorKey);
		}
	}
}
