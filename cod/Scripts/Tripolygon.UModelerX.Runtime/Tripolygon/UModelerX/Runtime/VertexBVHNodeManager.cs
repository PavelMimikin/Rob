using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class VertexBVHNodeManager : BVHNodeManager
	{
		public override void Build(EdMesh edMesh)
		{
		}

		public override List<Vector3> GetVerticesPos(int vertexID)
		{
			return null;
		}

		public override bool RayHit(Camera sceneCamera, Transform tm, int vertexID, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out float dist)
		{
			dist = default(float);
			return false;
		}

		private bool IsFaceBlocking(Camera sceneCamera, Transform tm, Ray ray, EdMesh edMesh, bool cameraBasedSelect, bool backfaceSelect, HashSet<int> faceIDs)
		{
			return false;
		}

		private bool IsVertexVisibleFromCamera(EdMesh edMesh, HashSet<int> faceIDs, Vector3 localCameraPos)
		{
			return false;
		}

		private Bounds CalcVertexBound(EdMesh edMesh, int vertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}
	}
}
