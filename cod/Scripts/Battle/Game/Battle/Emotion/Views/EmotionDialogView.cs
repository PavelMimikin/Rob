using Game.Battle.UniversalDialogViewMechanics.Sector.Views;
using UI;
using UnityEngine;

namespace Game.Battle.Emotion.Views
{
	public abstract class EmotionDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public PointerHoverButtonView BackgroundView { get; private set; }

		[field: SerializeField]
		public int SectorAmount { get; private set; }

		[field: SerializeField]
		public EmotionButtonView[] Buttons { get; private set; }

		[field: SerializeField]
		public SectorView SectorView { get; private set; }
	}
}
