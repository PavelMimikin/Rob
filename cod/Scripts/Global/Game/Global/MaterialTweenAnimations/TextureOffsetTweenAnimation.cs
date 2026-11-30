using LODGroupQuality;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Global.MaterialTweenAnimations
{
	public class TextureOffsetTweenAnimation : Vector2TweenAnimation
	{
		private enum TextureType
		{
			BaseMap = 0,
			Emission = 1
		}

		[SerializeField]
		private TextureType _textureType;

		[SerializeField]
		private MaterialInstanceProvider _materialInstanceProvider;

		[Header("Основной меш рендерер и его лоды с тем же материалом")]
		[SerializeField]
		private MeshRenderer[] _meshRenderers;

		private static readonly int _baseMapPropertyID;

		private static readonly int _emissionMapPropertyID;

		private static MaterialPropertyBlock _propBlock;

		private Material _materialInstance;

		private int _currentPropertyID;

		private Vector4 _defaultTilingAndOffset;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void SetValue(Vector2 offset)
		{
		}

		private void SetupMaterialInstance(Renderer rend)
		{
		}

		private void SetupDataUsingMaterial(Vector2 offset)
		{
		}

		private void SetupDataUsingMPB(Vector2 offset)
		{
		}

		private int GetPropertyID(TextureType textureType)
		{
			return 0;
		}
	}
}
