using UnityEngine;

namespace Game.Battle.Afak
{
	public class AfakSuppliesView : MonoBehaviour
	{
		[SerializeField]
		private Transform _parentTransform;

		[SerializeField]
		private MeshFilter _meshFilter;

		[SerializeField]
		private MeshRenderer _renderer;

		[Space]
		[SerializeField]
		private Mesh _syringeMesh;

		[SerializeField]
		private Mesh _staplerMesh;

		[SerializeField]
		private Mesh _bandageMesh;

		public void ActivateSyringe(Vector3 localPosition, Quaternion localRotation)
		{
		}

		public void ActivateStapler(Vector3 localPosition, Quaternion localRotation)
		{
		}

		public void ActivateBandage(Vector3 localPosition, Quaternion localRotation)
		{
		}

		public void Disable()
		{
		}
	}
}
