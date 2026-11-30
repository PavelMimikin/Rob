using Tripolygon.UModelerX.Runtime.MessagePack.Formatters;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity
{
	public sealed class GradientFormatter : IMessagePackFormatter<Gradient>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, Gradient value, IFormatterResolver formatterResolver)
		{
			return 0;
		}

		public Gradient Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
		{
			readSize = default(int);
			return null;
		}
	}
}
