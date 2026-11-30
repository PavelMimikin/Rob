using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace Utils.SoftwareOcclusionCulling.Debugger
{
	public class SoftwareOcclusionCullingDebugger : MonoBehaviour
	{
		[SerializeField]
		private RawImage _image;

		[SerializeField]
		private RawImage _imageDownsampled;

		[SerializeField]
		private bool _debuggingEnabled;

		private Texture2D _texture;

		private Texture2D _textureDownsampled;

		public void ManualUpdate(NativeArray<float> occlusionBuffer, NativeArray<float> occlusionBufferDownsampled, int occlusionDepthWidth, int occlusionDepthHeight, float2 viewportSize, float cameraNearClipPlane, float cameraFarClipPlane)
		{
		}

		private JobHandle ShowTexture(NativeArray<float> buffer, Texture2D texture2D, float cameraNearClipPlane, float cameraFarClipPlane)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		private void OnDisable()
		{
		}
	}
}
