using System.Collections.Generic;

namespace Game.Global.Analytics.Tpm.Tpm2
{
	public sealed class Tpm2CommandWriter
	{
		private const int SizeOffset = 2;

		private readonly List<byte> _bytes;

		public Tpm2CommandWriter(ushort tag, uint commandCode)
		{
		}

		public void WriteByte(byte value)
		{
		}

		public void WriteUInt16(ushort value)
		{
		}

		public void WriteUInt32(uint value)
		{
		}

		public byte[] ToArray()
		{
			return null;
		}
	}
}
