namespace System.Reflection.PortableExecutable;

internal readonly struct CodeViewDebugDirectoryData
{
	public Guid Guid { get; } = default;

	public int Age { get; } = 0;

	public string Path { get; } = null;

	internal CodeViewDebugDirectoryData(Guid guid, int age, string path)
	{
	}
}
