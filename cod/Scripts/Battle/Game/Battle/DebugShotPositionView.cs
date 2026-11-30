using Models.References;
using UnityEngine;

namespace Game.Battle
{
	public class DebugShotPositionView : MonoBehaviour
	{
		private bool _isVisible;

		private Vector3 _position;

		private Quaternion _rotation;

		private TripodDescription _tripod;

		[SerializeField]
		public float Height;

		[SerializeField]
		public Vector3 ShoulderOffset;

		[SerializeField]
		public float Hand;

		[SerializeField]
		public bool _useActualData;

		public void SetVisible(bool isVisible)
		{
		}

		public void SetParams(Vector3 position, Quaternion rotation, TripodDescription tripodDescription)
		{
		}

		private void OnDrawGizmos()
		{
		}

		private TripodDescription GetDrawTripod()
		{
			return default(TripodDescription);
		}

		private Quaternion GetHeading(Quaternion targetRot, Vector3 up)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}
	}
}
