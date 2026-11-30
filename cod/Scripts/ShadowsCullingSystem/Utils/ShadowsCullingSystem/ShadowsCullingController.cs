using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine;

namespace Utils.ShadowsCullingSystem
{
	public class ShadowsCullingController : MonoBehaviour
	{
		private const float _shadowCullDistanceSq = 62500f;

		private List<MeshRenderer> _meshRenderers;

		private ShadowsCuller _shadowsCuller;

		private Camera _camera;

		private JobHandle _jobHandle;

		private bool _jobsStarted;

		private void OnEnable()
		{
		}

		private void ReInitialize()
		{
		}

		public void ManualUpdate()
		{
		}

		private void LateUpdate()
		{
		}

		public void SetMeshRenderers(List<MeshRenderer> meshRenderers)
		{
		}

		private void Dispose()
		{
		}

		private void OnDisable()
		{
		}
	}
}
