using System;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters
{
	public sealed class NativeDateTimeArrayFormatter : IMessagePackFormatter<DateTime[]>, IMessagePackFormatter
	{
		public static readonly NativeDateTimeArrayFormatter Instance;

		public int Serialize(ref byte[] bytes, int offset, DateTime[] value, IFormatterResolver formatterResolver)
		{
			return 0;
		}

		public DateTime[] Deserialize(byte[] bytes, int offset, IFormatterResolver formatterResolver, out int readSize)
		{
			readSize = default(int);
			return null;
		}
	}
}
