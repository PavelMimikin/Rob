using UnityEngine;

namespace Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Data
{
	public struct PhysicsDebugManifoldPointData
	{
		public Vector3 WorldPositionOnA;

		public Vector3 WorldPositionOnB;

		public Vector3 LocalPositionOnA;

		public Vector3 LocalPositionOnB;

		public Vector3 WorldNormalOnB;

		public Vector3 LocalNormalOnA;

		public Vector3 LocalNormalOnB;

		public float Distance;

		public byte SurfaceTypeOnA;

		public byte SurfaceTypeOnB;

		public Color ColorA;

		public Color ColorB;
	}
}
