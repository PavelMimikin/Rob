using UnityEngine;

namespace IK
{
	public class ForearmStraightenerView : ManualBehaviour
	{
		[SerializeField]
		private Transform _elbow;

		[SerializeField]
		private Transform _ulna;

		[SerializeField]
		private Transform _wrist;

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float Weight { get; set; }

		public float TwistDistribution { get; set; }

		public float ArmTwistAngle { get; set; }

		public float ArmTwistWeight { get; set; }

		public override void ManualUpdate()
		{
		}
	}
}
