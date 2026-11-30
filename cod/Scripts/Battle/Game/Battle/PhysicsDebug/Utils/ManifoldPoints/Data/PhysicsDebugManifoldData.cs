using System;
using Models.Physics.Collections.Data;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Data
{
	[Serializable]
	public struct PhysicsDebugManifoldData
	{
		[HideInInspector]
		public PhysicsLinkedListData<PhysicsDebugManifoldPointData> ManifoldPoints;

		[Space]
		public Vector3[] ManifoldPointsPositionA;

		public Vector3[] ManifoldPointsPositionB;

		public float[] ManifoldPointsPositionDepth;

		public Vector3[] ManifoldPointsLinearVelocity;
	}
}
