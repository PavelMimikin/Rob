using System.Runtime.CompilerServices;
using Models.Models.Content;
using Models.Models.Emotion;
using Models.Models.OwnedItemsModel;
using Models.References.Character.Customizer;
using Models.References.Emotion;

namespace Models.Utils.Extensions
{
	public static class EmotionsExtensions
	{
		public static bool IsEmotionAvailable(EmotionDescription emotion, IOwnedItemsModel<EmotionDescription> ownedEmotions)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsActive(EmotionModel emotionModel)
		{
			return false;
		}

		public static void CalculateEmotionDuration(EmotionDescription emotion, CharacterSexDescription sex, ContentCacheModel contentCacheModel, out long preCastDuration, out long castDuration)
		{
			preCastDuration = default(long);
			castDuration = default(long);
		}

		public static void StartEmotion(EmotionModel emotionModel, long now, EmotionDescription emotion, CharacterSexDescription sex, ContentCacheModel contentCacheModel)
		{
		}

		public static void ClearEmotion(EmotionModel emotionModel)
		{
		}

		public static void RecalculateDurationRuntimeData(EmotionModel emotionModel, CharacterSexDescription sex, ContentCacheModel contentCacheModel)
		{
		}

		public static void ClearDurationRuntimeData(EmotionModel emotionModel)
		{
		}
	}
}
