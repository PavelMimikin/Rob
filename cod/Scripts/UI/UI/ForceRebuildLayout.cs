using UnityEngine;

namespace UI
{
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	public class ForceRebuildLayout : MonoBehaviour
	{
		private RectTransform _rectTransform;

		private void OnEnable()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
