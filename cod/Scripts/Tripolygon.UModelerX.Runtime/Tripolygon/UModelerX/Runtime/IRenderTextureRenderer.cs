using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public interface IRenderTextureRenderer
	{
		bool EnableCustomRenderer { get; }

		bool SetCamera(GameObject renderCameraGameObject, GameObject cameraSourceGameObject);

		void Render(string shaderTag);
	}
}
