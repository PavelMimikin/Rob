using References.Attributes;

namespace Models.References.Content;

[BinarySerializable]
public class ContentConfig
{
	public string LocationStaticGeometryFolderPath { get; }

	public string LocationRandomStaticGeometryFolderPath { get; }

	public string MovementAnimationsRelativePath { get; }

	public string EmotionAnimationsRelativePath { get; }

	public ContentConfig(string locationStaticGeometryFolderPath, string locationRandomStaticGeometryFolderPath, string movementAnimationsRelativePath, string emotionAnimationsRelativePath)
	{
	}

	public string GetRelativePathToLocationStaticGeometryFile(string filename)
	{
		return null;
	}

	public string GetRelativePathToLocationRandomStaticGeometryFile(string filename)
	{
		return null;
	}
}
