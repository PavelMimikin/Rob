using UnityEngine;

namespace Game.Global.SkinCenter.UI.Views
{
	public class SkinCenterContainerView : MonoBehaviour
	{
		private GameObject _content;

		private bool? _isActive;

		[field: SerializeField]
		public RectTransform Container { get; private set; }

		public void SetActive(bool value)
		{
		}
	}
}
