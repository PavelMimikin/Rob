using UI;
using UnityEngine;

namespace Game.Battle.Emotion.Views
{
	public class TouchEmotionDialogView : EmotionDialogView
	{
		[field: SerializeField]
		public ClickButtonView CloseButton { get; private set; }

		[field: SerializeField]
		public float ButtonAreaMinDistance { get; private set; }

		[field: SerializeField]
		public float ButtonAreaMaxDistance { get; private set; }
	}
}
