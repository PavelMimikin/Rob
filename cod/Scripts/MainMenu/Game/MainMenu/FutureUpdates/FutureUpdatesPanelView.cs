using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Game.MainMenu.FutureUpdates
{
	public class FutureUpdatesPanelView : MonoBehaviour
	{
		[SerializeField]
		private Image _banner;

		[SerializeField]
		private LocalizeStringEvent _title;

		[field: SerializeField]
		public RectTransform RectTransform { get; private set; }

		public void Init(global::UI.Text title, Sprite banner)
		{
		}
	}
}
