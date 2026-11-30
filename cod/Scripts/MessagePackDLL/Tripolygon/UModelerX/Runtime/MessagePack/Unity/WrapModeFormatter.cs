using Tripolygon.UModelerX.Runtime.MessagePack.Formatters;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Unity
{
	public sealed class WrapModeFormatter : IMessagePackFormatter<WrapMode>, IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, WrapMode value, IFormatterResolver formatterResolver)
		{
			return 0;
		}

		public WrapMode Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
		{
			readSize = default(int);
			return (WrapMode)0;
		}
	}
}
