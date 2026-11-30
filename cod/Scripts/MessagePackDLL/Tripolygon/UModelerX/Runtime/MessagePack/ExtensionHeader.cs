namespace Tripolygon.UModelerX.Runtime.MessagePack
{
	public struct ExtensionHeader
	{
		public sbyte TypeCode { get; private set; }

		public uint Length { get; private set; }

		public ExtensionHeader(sbyte typeCode, uint length)
		{
			TypeCode = 0;
			Length = 0u;
		}
	}
}
