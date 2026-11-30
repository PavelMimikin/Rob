using Game.Global.SkinCenter.UI.Views;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterSingleTabView : SkinCenterContainerView
	{
		[field: SerializeField]
		public ClickButtonView Button { get; private set; }

		[field: SerializeField]
		private StateElementBase Selected { get; set; }

		[field: SerializeField]
		private bool ChangeInteractOnSelect { get; set; }

		public void SetSelected(bool selected)
		{
		}
	}
}
