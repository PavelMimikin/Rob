using Core.Updater;
using Game.Battle.Emotion.Models;
using Utils.UiState;

namespace Game.Battle.Emotion
{
	public class EmotionUpdater : IUpdater
	{
		private readonly EmotionDialogModel _emotionDialogModel;

		private readonly StateElementBase _emotionState;

		private bool _isVisible;

		public EmotionUpdater(EmotionDialogModel emotionDialogModel, StateElementBase emotionState)
		{
		}

		public void Update()
		{
		}
	}
}
