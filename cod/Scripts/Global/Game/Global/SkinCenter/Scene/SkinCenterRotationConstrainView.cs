using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterRotationConstrainView : MonoBehaviour
	{
		[field: SerializeField]
		public float RotationMinLimit { get; set; }

		[field: SerializeField]
		public float RotationMaxLimit { get; set; }
	}
}
