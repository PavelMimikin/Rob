namespace System.Reflection.Metadata;

internal readonly struct ModuleDefinition
{
	private readonly MetadataReader _reader = null;

	public int Generation => 0;

	public StringHandle Name => default;

	public GuidHandle Mvid => default;

	public GuidHandle GenerationId => default;

	public GuidHandle BaseGenerationId => default;

	internal ModuleDefinition(MetadataReader reader)
	{
	}

	public CustomAttributeHandleCollection GetCustomAttributes()
	{
		return default;
	}
}
