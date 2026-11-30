using LODGroupQuality;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Global.MaterialTweenAnimations
{
	public class MaterialEmissionTweenAnimation : TweenAnimation
	{
		[SerializeField]
		private MaterialInstanceProvider _materialInstanceProvider;

		[Header("Основной меш рендерер и его лоды с тем же материалом")]
		[SerializeField]
		private MeshRenderer[] _meshRenderers;

		[ColorUsage(true, true)]
		[SerializeField]
		private Color _from;

		[ColorUsage(true, true)]
		[SerializeField]
		private Color _to;

		private static readonly int _emissionColorID;

		private static MaterialPropertyBlock _propBlock;

		private Material _materialInstance;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void SetAnimationProgress(float progress)
		{
		}

		private void SetValue(Color value)
		{
		}

		private void SetupMaterialInstance(Renderer rend)
		{
		}

		private void SetupDataUsingMaterial(Color color)
		{
		}

		private void SetupDataUsingMPB(Color color)
		{
		}
	}
}
