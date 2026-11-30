using TMPro;
using UnityEngine;

namespace UI
{
	public class ShortenedProxyTextSetter : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _messageLabel;

		[SerializeField]
		private RectTransform _containerReference;

		[SerializeField]
		private int _singleLineHeight;

		[SerializeField]
		private int _fitInLinesCount;

		[SerializeField]
		private bool _shorten;

		private string _originalText;

		public void SetText(string text)
		{
		}

		private string Fit(string text, out float estimatedHeight)
		{
			estimatedHeight = default(float);
			return null;
		}

		private void OnRectTransformDimensionsChange()
		{
		}

		private bool Fits(string s, out float h)
		{
			h = default(float);
			return false;
		}
	}
}
