using UnityEngine;

namespace Utils.BuilderCoverageBrush.Runtime
{
	[ExecuteInEditMode]
	public class CoverageBrushTextureUpdaterView : MonoBehaviour
	{
		private const string AnisotropicFilteringForcedOn = "_ANISOTROPIC_FILTERING_FORCED_ON";

		private static readonly int CoverageTexture;

		private static readonly int CoverageTextureOffsetWS;

		private static readonly int CoverageTextureSizeWS;

		[SerializeField]
		private Texture2D _texture;

		[SerializeField]
		private Vector2 _textureOffsetWS;

		[SerializeField]
		private float _textureSizeWS;

		public void Initialize(Texture2D texture, Vector2 textureOffsetWS, float textureSizeWS)
		{
		}

		public static void SetShaderUniforms(Texture2D texture, Vector2 textureOffsetWS, float textureSizeWS)
		{
		}

		private void Update()
		{
		}
	}
}
