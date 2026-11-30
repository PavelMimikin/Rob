using UnityEngine;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableSimpleView : BreakableBaseView
	{
		private Material _material;

		[field: SerializeField]
		public MeshRenderer MeshRenderer { get; private set; }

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
