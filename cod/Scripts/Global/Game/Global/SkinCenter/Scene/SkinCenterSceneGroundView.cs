using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterSceneGroundView : MonoBehaviour
	{
		private static int _TransparencyHorizonLevel;

		[SerializeField]
		private MeshRenderer _meshRenderer;

		public void SetReflectionData(float transparencyHorizonLevel)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
