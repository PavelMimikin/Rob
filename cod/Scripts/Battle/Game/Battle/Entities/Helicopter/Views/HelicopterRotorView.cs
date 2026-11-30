using UnityEngine;

namespace Game.Battle.Entities.Helicopter.Views
{
	public class HelicopterRotorView : MonoBehaviour
	{
		[SerializeField]
		public Vector3 RotationAxis;

		[field: SerializeField]
		public Transform Transform { get; private set; }

		public void SetRotation(float angleDeg)
		{
		}
	}
}
