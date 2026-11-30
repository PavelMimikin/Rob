using Game.Battle.BreakableCollider;
using UnityEngine;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class CompositeBreakableAnimationView : MonoBehaviour
	{
		[SerializeField]
		private BreakableBaseView[] _breakableViews;

		public void SetProbeUsage(MeshRenderer[] viewRenderers)
		{
		}

		public void SetLocalBounds(float size)
		{
		}

		public void SetEnabledMeshRenderer(bool isEnabled)
		{
		}

		public void SetTime(float time)
		{
		}

		public void SetFrameBox(Vector3 frame)
		{
		}

		public void SetHit(Vector3 point, float direction, BreakableColliderHitTypeViewDescription breakableHitTypeDescription)
		{
		}

		public void SetAnimationIndex(BreakableColliderHitTypeViewDescription breakableHitTypeDescription)
		{
		}

		public void SetHitVector(Vector3 normal)
		{
		}
	}
}
