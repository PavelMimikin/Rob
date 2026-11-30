using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.Physics.PhysicsBodies;
using UnityEngine;

namespace Utils.PhysicsHitBoxDebugRenderer
{
	public class PlayerHitBoxDebugRenderer : IPlayerHitBoxDebugRenderer
	{
		public void OnDrawGizmosHitBoxShapes(HitBoxShapesData shapes, Color color)
		{
		}

		public void OnDrawGizmosHitBoxShapes(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color)
		{
		}

		public void OnDrawGizmosHitBoxLocalAABB(HitBoxesData data, Color color)
		{
		}

		public void OnDrawGizmosHitBoxLocalAABB(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color)
		{
		}

		public void OnDrawGizmosHitBoxGlobalAABB(HitBoxesData data, Color color)
		{
		}

		public void OnDrawGizmosHitBoxGlobalAABB(HitBoxesData data, PhysicsBodyId excludedBodyId, Color color)
		{
		}

		private static void DrawHitBoxShapes(HitBoxesData data, [In][IsReadOnly] ref HitBoxData hitBox, Color color)
		{
		}

		private static void DrawHitBoxLocalAABB(HitBoxesData data, [In][IsReadOnly] ref HitBoxData hitBox, Color color)
		{
		}
	}
}
