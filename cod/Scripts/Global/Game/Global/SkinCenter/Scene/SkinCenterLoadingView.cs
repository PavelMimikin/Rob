using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterLoadingView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform ViewPoint { get; private set; }

		[field: SerializeField]
		public SkinCenterRotationView RotateView { get; private set; }
	}
}
