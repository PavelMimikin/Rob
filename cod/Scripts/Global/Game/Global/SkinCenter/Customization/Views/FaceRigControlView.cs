using UnityEngine;

namespace Game.Global.SkinCenter.Customization.Views
{
	public class FaceRigControlView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform EyeLeftBone { get; private set; }

		[field: SerializeField]
		public Transform EyelidUpLeftBone { get; private set; }

		[field: SerializeField]
		public Transform EyelidDownLeftBone { get; private set; }

		[field: SerializeField]
		public Transform EyeRightBone { get; private set; }

		[field: SerializeField]
		public Transform EyelidUpRightBone { get; private set; }

		[field: SerializeField]
		public Transform EyelidDownRightBone { get; private set; }
	}
}
