using UnityEngine;

namespace IK
{
	public class DiscardTransformView : MonoBehaviour
	{
		[SerializeField]
		private Transform[] _transforms;

		private Transform[] _takenTransforms;

		private Vector3[] _localPositions;

		private Quaternion[] _localRotations;

		public void Take()
		{
		}

		public void Discard()
		{
		}
	}
}
