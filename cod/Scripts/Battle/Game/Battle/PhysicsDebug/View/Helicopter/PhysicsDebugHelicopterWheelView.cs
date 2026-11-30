using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.Helicopter
{
	public class PhysicsDebugHelicopterWheelView : MonoBehaviour
	{
		public bool GroundFound;

		public float GroundContactDistance;

		public float SpringLengthFromData;

		public float SpringLengthCalculated;

		public float SpringContactDepth;

		public float SpringContactSpeed;

		public float ContactDepth;

		public float ContactSpeed;

		public float Stiffness;

		public float Damper;

		public float LinkVelocityAlongSuspensionDirection;

		public float IdleForce;

		public float StiffnessForce;

		public float DamperForce;

		public float TotalForce;
	}
}
