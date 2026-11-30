using UnityEngine;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableViewCubeView : BreakableBaseView
	{
		private Material _material;

		[field: SerializeField]
		public MeshRenderer MeshRendererFar { get; private set; }

		[field: SerializeField]
		public MeshRenderer MeshRendererLeft { get; private set; }

		[field: SerializeField]
		public MeshRenderer MeshRendererNear { get; private set; }

		[field: SerializeField]
		public MeshRenderer MeshRendererRight { get; private set; }

		[field: SerializeField]
		public MeshRenderer MeshRendererTop { get; private set; }

		protected override Material Material
		{
			get
			{
				return null;
			}
		}

		public override void SetProbeUsage(MeshRenderer[] viewRenderers)
		{
		}

		public override void SetEnabledMeshRenderer(bool isEnabled)
		{
		}

		public override void SetLocalBounds(float size)
		{
		}

		public override void ResetOnDisposeContent()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
