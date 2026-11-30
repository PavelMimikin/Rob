using UI;
using UnityEngine;

namespace Game.Global.SkinCenter.UI.Views
{
	public class SkinCenterTattooInfoView : SkinCenterContainerView
	{
		[SerializeField]
		private SkinCenterContainerView _descriptionContainer;

		[SerializeField]
		private TextLabel<int, int> _description;

		[field: SerializeField]
		public ToggleStateView ClothesToggle { get; private set; }

		[field: SerializeField]
		public ToggleStateView TattooSetToggle { get; private set; }

		public void ShowDescription(int ownedCount, int maxCount)
		{
		}

		public void HideDescription()
		{
		}
	}
}
