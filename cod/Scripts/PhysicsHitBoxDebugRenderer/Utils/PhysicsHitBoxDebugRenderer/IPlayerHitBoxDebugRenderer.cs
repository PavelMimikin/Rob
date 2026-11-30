using Models.HitBox.Data;
using Models.Physics.PhysicsBodies;
using UnityEngine;

namespace Utils.PhysicsHitBoxDebugRenderer
{
	public interface IPlayerHitBoxDebugRenderer
	{
		void OnDrawGizmosHitBoxShapes(HitBoxShapesData shapes, Color color);

		void OnDrawGizmosHitBoxShapes(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color);

		void OnDrawGizmosHitBoxLocalAABB(HitBoxesData data, Color color);

		void OnDrawGizmosHitBoxLocalAABB(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color);

		void OnDrawGizmosHitBoxGlobalAABB(HitBoxesData data, Color color);

		void OnDrawGizmosHitBoxGlobalAABB(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color);
	}
}
