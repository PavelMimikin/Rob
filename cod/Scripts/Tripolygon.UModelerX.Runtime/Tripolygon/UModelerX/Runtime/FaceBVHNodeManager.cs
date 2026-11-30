using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class FaceBVHNodeManager : BVHNodeManager
	{
		public override void Build(EdMesh edMesh)
		{
		}

		public override List<Vector3> GetVerticesPos(int faceID)
		{
			return null;
		}

		public override bool RayHit(Camera sceneCamera, Transform tm, int faceID, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out float dist)
		{
			dist = default(float);
			return false;
		}

		private bool IsFaceVisibleFromCamera(Ray ray, EdMesh edMesh, int faceID)
		{
			return false;
		}

		private Bounds CalcFaceBound(EdMesh edMesh, int faceID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}
	}
}
