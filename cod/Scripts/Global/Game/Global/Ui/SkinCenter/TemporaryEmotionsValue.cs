using System;
using Framework.Replication.Enum;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter;
using Models.References.Achievement;
using Models.References.Emotion;

namespace Game.Global.UI.SkinCenter
{
	public sealed class TemporaryEmotionsValue : TemporaryEnumValue<EmotionDescription>
	{
		private readonly EmotionSlotDescription _slot;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly UnlockedSkinsCategoryPrefsModel<EmotionDescription> _unlockedSkinsCategoryPrefsModel;

		public override EmotionDescription OriginalValue
		{
			get
			{
				return null;
			}
		}

		public TemporaryEmotionsValue(EmotionSlotDescription slot, SkinCenterModel skinCenterModel, UnlockedSkinsCategoryPrefsModel<EmotionDescription> unlockedSkinsCategoryPrefsModel)
			: base((ReadOnlyEnum<EmotionDescription>)null, (EmotionDescription)null)
		{
		}

		protected override int GetCryptoPriceToBuy(EmotionDescription emotion)
		{
			return 0;
		}

		protected override bool IsOwned(EmotionDescription selectedEmotion)
		{
			return false;
		}

		protected override ValueTuple<int, int> GetParts(EmotionDescription selectedEmotion)
		{
			return default(ValueTuple<int, int>);
		}

		protected override void SetValue(EmotionDescription value)
		{
		}

		protected override int GetImprisonmentYearsRequired(EmotionDescription value)
		{
			return 0;
		}

		protected override bool TryGetAchievementRequired(EmotionDescription value, out AchievementDescription achievementDescription)
		{
			achievementDescription = null;
			return false;
		}

		protected override int GetNewlyUnlockedCountFor(EmotionDescription value)
		{
			return 0;
		}

		protected override void ClearNewlyUnlockedCountFor(EmotionDescription value)
		{
		}

		public override int GetNewlyUnlockedCount()
		{
			return 0;
		}
	}
}
