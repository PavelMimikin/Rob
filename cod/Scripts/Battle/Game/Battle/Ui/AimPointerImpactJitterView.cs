using UnityEngine;

namespace Game.Battle.Ui
{
	public class AimPointerImpactJitterView : MonoBehaviour
	{
		[SerializeField]
		private Vector2 _randomPositionMaxOffset;

		[SerializeField]
		private float _randomRotationMaxRoll;

		[SerializeField]
		private RectTransform _rect;

		[SerializeField]
		private float _originalRoll;

		public void Hit()
		{
		}
	}
}
