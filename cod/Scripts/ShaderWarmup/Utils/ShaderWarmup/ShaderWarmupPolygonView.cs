using UnityEngine;

namespace Utils.ShaderWarmup
{
	public class ShaderWarmupPolygonView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform PlayerStandPoint { get; private set; }

		[field: SerializeField]
		public Transform LookAtPoint { get; private set; }

		[field: SerializeField]
		public Transform ShowcaseRoot { get; private set; }
	}
}
