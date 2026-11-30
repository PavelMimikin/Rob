using UnityEngine;

namespace Utils.Builder.Content.TerrainTopDownTextures
{
	[ExecuteInEditMode]
	public class TerrainTopDownTexturesController : MonoBehaviour
	{
		private static readonly int _terrainHeightTexture;

		private static readonly int _terrainCameraPositionAndAreaExtents;

		private static readonly int _terrainHeightMinMax;

		[field: SerializeField]
		public TerrainTopDownTexturesData TerrainTopDownTexturesData { private get; set; }

		private void Update()
		{
		}
	}
}
