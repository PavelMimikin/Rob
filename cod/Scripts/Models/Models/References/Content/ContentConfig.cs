using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Content
{
	[BinarySerializable]
	public class ContentConfig
	{
		[CompilerGenerated]
		private readonly string _003CLocationStaticGeometryFolderPath_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CLocationRandomStaticGeometryFolderPath_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CMovementAnimationsRelativePath_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CEmotionAnimationsRelativePath_003Ek__BackingField;

		public string LocationStaticGeometryFolderPath
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationStaticGeometryFolderPath_003Ek__BackingField;
			}
		}

		public string LocationRandomStaticGeometryFolderPath
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationRandomStaticGeometryFolderPath_003Ek__BackingField;
			}
		}

		public string MovementAnimationsRelativePath
		{
			[CompilerGenerated]
			get
			{
				return _003CMovementAnimationsRelativePath_003Ek__BackingField;
			}
		}

		public string EmotionAnimationsRelativePath
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionAnimationsRelativePath_003Ek__BackingField;
			}
		}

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
}
