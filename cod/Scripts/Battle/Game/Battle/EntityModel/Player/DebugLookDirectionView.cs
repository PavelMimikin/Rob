using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class DebugLookDirectionView : MonoBehaviour
	{
		[SerializeField]
		public Transform position;

		[SerializeField]
		public Transform rotation;

		public Vector3 Transform { get; set; }

		public Vector3 LookDirection { get; set; }
	}
}
