using TMPro;
using UnityEngine;

namespace UI
{
	public class UiGraphTooltipView : MonoBehaviour
	{
		[SerializeField]
		private GameObject _tooltipRoot;

		[SerializeField]
		private RectTransform _line;

		[SerializeField]
		private RectTransform _value;

		[field: SerializeField]
		public TextMeshProUGUI Text { get; private set; }

		public void SetActive(bool isActive)
		{
		}

		public void SetPosition(Vector2 position)
		{
		}
	}
}
