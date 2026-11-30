using UnityEngine;

namespace Game.Global.SkinCenter.UI.Views
{
	public class SkinCenterRequirementPositionView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _requirement;

		[SerializeField]
		private RectTransform _content;

		[SerializeField]
		private RectTransform _scroll;

		private readonly Vector3[] _worldCorners;

		private void LateUpdate()
		{
		}
	}
}
