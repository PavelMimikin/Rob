namespace Tripolygon.UModelerX.Runtime.MessagePack;

public struct ExtensionHeader
{
	public sbyte TypeCode { get; private set; } = 0;

	public uint Length { get; private set; } = 0u;

	public ExtensionHeader(sbyte typeCode, uint length)
	{
	}
}
