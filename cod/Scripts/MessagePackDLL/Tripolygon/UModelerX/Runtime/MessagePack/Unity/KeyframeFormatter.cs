using Tripolygon.UModelerX.Runtime.MessagePack.Formatters;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity
{
	public sealed class KeyframeFormatter : IMessagePackFormatter<Keyframe>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, Keyframe value, IFormatterResolver formatterResolver)
		{
			return 0;
		}

		public Keyframe Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			readSize = default(int);
			return default(Keyframe);
		}
	}
}
