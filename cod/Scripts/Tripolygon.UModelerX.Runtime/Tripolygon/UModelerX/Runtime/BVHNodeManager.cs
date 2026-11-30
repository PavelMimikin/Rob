using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public abstract class BVHNodeManager
	{
		public class BoundVolume
		{
			public Bounds bounds;

			public int parent;

			public int left;

			public int right;

			public int offset;

			public int count;

			public bool isleaf
			{
				get
				{
					return false;
				}
			}
		}

		protected EdMesh edMesh;

		public int root;

		public List<int> childIDs;

		public List<int> elementIDs;

		public List<BoundVolume> bvs;

		private ulong[] dirtyMask;

		private bool refitting;

		public abstract void Build(EdMesh mesh);

		public abstract bool RayHit(Camera sceneCamera, Transform tm, int elementID, Ray ray, bool cameraBasedSelect, bool backfaceSelect, out float dist);

		public abstract List<Vector3> GetVerticesPos(int elementID);

		protected void Build(Bounds[] itemBounds, int[] elementIDs, int bins_segment = 1, int max_depth = 12)
		{
		}

		private int MergeBV(List<int> bins, Bounds bounds, int total, int parent = -1)
		{
			return 0;
		}

		private static Bounds CalcBound(Bounds[] bounds, IList<int> index, int offset, int count)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		private static Bounds CalcBound(Bounds[] bounds)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		private Bounds CalcBVBound(IList<int> bv)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		private int Subdivide(int offset, int count, Bounds[] itemBounds, Bounds bounds, int parent, int level)
		{
			return 0;
		}

		private int CreateLeaf(int offset, int count, Bounds bounds, int parent)
		{
			return 0;
		}

		private int SplitBoundsBasedOnAxis(int offset, int count, Bounds[] leafBounds, Bounds bounds, int axis)
		{
			return 0;
		}

		private int PartitionList(List<int> list, Bounds[] leafBounds, int offset, int count, int axis, float pivot)
		{
			return 0;
		}

		private int LongestAxis(Vector3 v)
		{
			return 0;
		}

		private int FindBalancedAxis(Bounds[] bounds, Vector3 center)
		{
			return 0;
		}

		public void ExpandBound(int elementID, Bounds bounds)
		{
		}

		public void AddBound(int elementID, Bounds bounds)
		{
		}

		public void KillBounds(int elementID)
		{
		}

		private void SetMask(int node)
		{
		}

		protected bool CheckIfBoundsExceed(Bounds origin, Bounds overlap)
		{
			return false;
		}

		public void Refiting()
		{
		}

		private ulong UpdateBVHBound(int offset, ulong mask)
		{
			return 0uL;
		}

		private bool UpdateBound(int parent, int child)
		{
			return false;
		}

		private int FindLeafRecur(int node, int id)
		{
			return 0;
		}

		private int FindLeafRecur(int node, Bounds bounds)
		{
			return 0;
		}

		private float CalculateBoundsOverlap(Bounds bounds1, Bounds bounds2)
		{
			return 0f;
		}

		private float Distance(Bounds bounds1, Bounds bounds2)
		{
			return 0f;
		}

		private void PrintInfo()
		{
		}
	}
}
