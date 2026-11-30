namespace Tripolygon.UModelerX.Runtime.MessagePack
{
	public struct ExtensionResult
	{
		public sbyte TypeCode { get; private set; }

		public byte[] Data { get; private set; }

		public ExtensionResult(sbyte typeCode, byte[] data)
		{
			TypeCode = 0;
			Data = null;
		}
	}
}
