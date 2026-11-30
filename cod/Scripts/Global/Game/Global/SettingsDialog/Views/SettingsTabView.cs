using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.SettingsDialog.Views
{
	public abstract class SettingsTabView : MonoBehaviour
	{
		[SerializeField]
		private Canvas _canvas;

		[SerializeField]
		private GraphicRaycaster _graphicRaycaster;

		[SerializeField]
		private LayoutElement _layoutElement;

		[field: SerializeField]
		public SettingsElementView[] ElementsView { get; private set; }

		public void SetVisible(bool isVisible)
		{
		}
	}
}
