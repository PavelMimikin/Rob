using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Character;

namespace Models.References.Emotion
{
	public static class EmotionDescriptionBinarySerializer
	{
		public static void WriteEmotionDescription(this IBinaryWriteStream stream0, EmotionDescription value)
		{
		}

		public static bool TryReadEmotionDescription(this IBinaryReadStream stream0, ReadOnlyEnum<EmotionBlendTreeDescription> EmotionBlendTreeDescriptionEnum, out EmotionDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
