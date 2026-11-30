using Models.References.Colliders;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.Kinematic
{
	public class PhysicsDebugKinematicObjectView : MonoBehaviour
	{
		private CollidersDescription _colliders;

		private Color _color;

		public void SetCollidersForRender(CollidersDescription colliders, Color color)
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
