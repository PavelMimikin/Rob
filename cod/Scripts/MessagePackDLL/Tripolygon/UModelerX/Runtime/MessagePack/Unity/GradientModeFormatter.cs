using Tripolygon.UModelerX.Runtime.MessagePack.Formatters;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity
{
	public sealed class GradientModeFormatter : IMessagePackFormatter<GradientMode>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, GradientMode value, IFormatterResolver formatterResolver)
		{
			return 0;
		}

		public GradientMode Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
		{
			readSize = default(int);
			return (GradientMode)0;
		}
	}
}
