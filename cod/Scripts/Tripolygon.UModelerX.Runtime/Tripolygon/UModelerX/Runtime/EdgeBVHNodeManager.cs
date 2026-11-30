using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdgeBVHNodeManager : BVHNodeManager
	{
		public override void Build(EdMesh edMesh)
		{
		}

		public override List<Vector3> GetVerticesPos(int edgeID)
		{
			return null;
		}

		public override bool RayHit(Camera sceneCamera, Transform tm, int edgeID, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out float dist)
		{
			dist = default(float);
			return false;
		}

		private bool IsFaceBlocking(Camera sceneCamera, Transform tm, Ray ray, EdMesh edMesh, bool cameraBasedSelect, bool backfaceSelect, HashSet<int> faceIDs)
		{
			return false;
		}

		private bool IsEdgeVisibleFromCamera(Ray ray, EdMesh edMesh, HashSet<int> faceIDs)
		{
			return false;
		}

		private Bounds CalcEdgeBound(EdMesh edMesh, int edgeID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}
	}
}
