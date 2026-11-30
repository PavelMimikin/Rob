using Game.Global.UI;
using UnityEngine;

namespace Game.Battle.Emotion.Views
{
	public class KeyboardEmotionDialogView : EmotionDialogView
	{
		[field: SerializeField]
		public InputTextView[] InputTextViews { get; private set; }

		[field: SerializeField]
		public float AimDeadZoneDistance { get; private set; }

		[field: SerializeField]
		public float AimMaxDistance { get; private set; }
	}
}
