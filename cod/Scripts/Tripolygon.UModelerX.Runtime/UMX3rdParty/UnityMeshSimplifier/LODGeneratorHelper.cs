using UnityEngine;

namespace UMX3rdParty.UnityMeshSimplifier
{
	[AddComponentMenu("Rendering/LOD Generator Helper")]
	public sealed class LODGeneratorHelper : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("The fade mode used by the created LOD group.")]
		private LODFadeMode fadeMode;

		[SerializeField]
		[Tooltip("If the cross-fading should be animated by time.")]
		private bool animateCrossFading;

		[SerializeField]
		[Tooltip("If the renderers under this game object and any children should be automatically collected.")]
		private bool autoCollectRenderers;

		[SerializeField]
		[Tooltip("The simplification options.")]
		private SimplificationOptions simplificationOptions;

		[SerializeField]
		[Tooltip("The path within the assets directory to save the generated assets. Leave this empty to use the default path.")]
		private string saveAssetsPath;

		[SerializeField]
		[Tooltip("The LOD levels.")]
		private LODLevel[] levels;

		[SerializeField]
		private bool isGenerated;

		public LODFadeMode FadeMode
		{
			get
			{
				return (LODFadeMode)0;
			}
			set
			{
			}
		}

		public bool AnimateCrossFading
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool AutoCollectRenderers
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public SimplificationOptions SimplificationOptions
		{
			get
			{
				return default(SimplificationOptions);
			}
			set
			{
			}
		}

		public string SaveAssetsPath
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public LODLevel[] Levels
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool IsGenerated
		{
			get
			{
				return false;
			}
		}

		private void Reset()
		{
		}
	}
}
