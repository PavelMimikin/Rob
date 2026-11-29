namespace System.Reflection.Metadata;

internal readonly struct EventDefinition
{
	private readonly MetadataReader _reader = null;

	private readonly int _rowId = 0;

	private EventDefinitionHandle Handle => default;

	public StringHandle Name => default;

	public EventAttributes Attributes => EventAttributes.None;

	public EntityHandle Type => default;

	internal EventDefinition(MetadataReader reader, EventDefinitionHandle handle)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}

	public EventAccessors GetAccessors()
	{
		return default;
	}
}
