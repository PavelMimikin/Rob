using TMPro;
using UnityEngine;

namespace UI
{
	[ExecuteAlways]
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class RebuildLayoutOnTextChange : MonoBehaviour
	{
		private TextMeshProUGUI _tmpText;

		private RectTransform _rt;

		private void OnEnable()
		{
		}

		private RectTransform FindLayout()
		{
			return null;
		}

		private void Rebuild()
		{
		}

		private void OnDisable()
		{
		}
	}
}
