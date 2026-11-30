using UnityEngine;

namespace Game.Battle.EntityModel.Helicopter.Views
{
	public class HelicopterChassisView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform Transform { get; private set; }

		[field: SerializeField]
		public Transform BottomPointTransform { get; private set; }

		public Vector3 GetBottomPointPosition()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public float GetRotationDeg()
		{
			return 0f;
		}

		public void SetRotationDeg(float angleDeg)
		{
		}
	}
}
