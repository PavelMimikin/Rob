using UnityEngine;

namespace Game.Battle.Entities.Helicopter.Views
{
	public class HelicopterBladeBlurView : MonoBehaviour
	{
		[SerializeField]
		private MeshRenderer[] _bladeMeshRenderers;

		[SerializeField]
		private MeshRenderer[] _blurMeshRenderers;

		private MaterialPropertyBlock _propertyBlock;

		private void Awake()
		{
		}

		public void UpdateBlurMeshRenderers(float normalizedRotationSpeed)
		{
		}

		public void UpdateBladeMeshRenderers(float normalizedRotationSpeed)
		{
		}

		public void SetActiveBlurMeshRenderers(bool isActive)
		{
		}

		public void SetActiveBladeMeshRenderers(bool isActive)
		{
		}
	}
}
