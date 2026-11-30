namespace Game.Global.Analytics.Tpm.Tpm2
{
	public sealed class Tpm2ResponseReader
	{
		private readonly byte[] _data;

		public int Position { get; private set; }

		public Tpm2ResponseReader(byte[] data, int position)
		{
		}

		public byte ReadByte()
		{
			return 0;
		}

		public ushort ReadUInt16()
		{
			return 0;
		}

		public uint ReadUInt32()
		{
			return 0u;
		}

		public void ExpectUInt32(uint expected)
		{
		}

		public byte[] ReadBytes(int count)
		{
			return null;
		}

		public void Skip(int count)
		{
		}

		private void Require(int count)
		{
		}
	}
}
