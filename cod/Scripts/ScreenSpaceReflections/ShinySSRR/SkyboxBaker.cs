using UnityEngine;

namespace ShinySSRR
{
	[ExecuteAlways]
	public class SkyboxBaker : MonoBehaviour
	{
		private const string BAKER_CAM_NAME = "SSR_SkyboxBaker";

		public static bool needSkyboxUpdate;

		private RenderTexture skyboxCubemap;

		private float lastSkyboxSnapshotTime;

		private ShinyScreenSpaceRaytracedReflections settings;

		private Camera cam;

		private RenderTextureFormat currentSkyboxFormat;

		private Camera bakerCam;

		private GameObject bakerGO;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void LateUpdate()
		{
		}

		private void ReleaseSkyboxCubemap()
		{
		}

		private void ReleaseBakerCamera()
		{
		}

		private void CleanupOrphanedBakerCameras()
		{
		}

		private void EnsureBakerCamera()
		{
		}

		public void UpdateSkyboxCubemap()
		{
		}
	}
}
