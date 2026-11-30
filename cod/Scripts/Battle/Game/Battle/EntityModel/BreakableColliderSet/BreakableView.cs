using UnityEngine;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableView : BreakableBaseView
	{
		private Material _material;

		[field: SerializeField]
		public MeshRenderer MeshRendererIn { get; private set; }

		[field: SerializeField]
		public MeshRenderer MeshRendererOut { get; private set; }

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

		public override void SetLocalBounds(float size)
		{
		}

		public override void SetEnabledMeshRenderer(bool isEnabled)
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
