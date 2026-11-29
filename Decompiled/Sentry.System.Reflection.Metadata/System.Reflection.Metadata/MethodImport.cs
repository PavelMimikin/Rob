namespace System.Reflection.Metadata;

internal readonly struct MethodImport
{
	private readonly MethodImportAttributes _attributes = MethodImportAttributes.None;

	private readonly StringHandle _name = default;

	private readonly ModuleReferenceHandle _module = default;

	public MethodImportAttributes Attributes => MethodImportAttributes.None;

	public StringHandle Name => default;

	public ModuleReferenceHandle Module => default;

	internal MethodImport(MethodImportAttributes attributes, StringHandle name, ModuleReferenceHandle module)
	{
	}
}
