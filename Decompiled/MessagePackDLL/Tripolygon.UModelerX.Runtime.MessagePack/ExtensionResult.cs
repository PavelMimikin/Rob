namespace Tripolygon.UModelerX.Runtime.MessagePack;

public struct ExtensionResult
{
	public sbyte TypeCode { get; private set; } = 0;

	public byte[] Data { get; private set; } = null;

	public ExtensionResult(sbyte typeCode, byte[] data)
	{
	}
}
