namespace System.Reflection.Metadata;

internal readonly struct InterfaceImplementation
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private InterfaceImplementationHandle Handle => default;

	public EntityHandle Interface => default;

	internal InterfaceImplementation(MetadataReader reader, InterfaceImplementationHandle handle)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
