using Game.Battle.Emotion.Models;
using Game.Battle.Emotion.Views;
using Game.Shared.Models;
using Models.Models.CrouchStandUp;
using Models.Prediction.BattleInput;
using Models.References.Emotion;

namespace Game.Battle.Emotion
{
	public class EmotionButtonActions
	{
		private readonly EmotionDialogModel _emotionDialogModel;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly PersonalNotificationModel _notificationModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly EmotionDialogView _view;

		public EmotionButtonActions(EmotionDialogModel emotionDialogModel, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel, CrouchStandUpModel crouchStandUpModel, PersonalNotificationModel notificationModel, LocalizationKeys localizationKeys, EmotionDialogView view)
		{
		}

		public void PlayEmotion(EmotionSlotDescription emotionSlotDescription)
		{
		}

		public void CloseDialog()
		{
		}

		public void PlayEmotionOrClose(int sectorIndex)
		{
		}
	}
}
