using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public struct EdUVHelper
	{
		private readonly EdMesh edMesh;

		private readonly int uvID;

		public bool IsAlive
		{
			get
			{
				return false;
			}
		}

		public Vector2 UV
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public int VertexID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int UVChannel
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public int GetID()
		{
			return 0;
		}

		public EdUVHelper(EdMesh inEdMesh, int inUVID)
		{
			edMesh = null;
			uvID = 0;
		}

		public ref EdUV GetUV()
		{
			throw null;
		}

		public int IslandID()
		{
			return 0;
		}

		public int GetUVChannel()
		{
			return 0;
		}

		public bool IsMaterialChannelFilter(int materialIndex, int uvChannel)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		public int CountLoops(int uvChannel)
		{
			return 0;
		}

		public void FindAllLoopIDs(out HashSet<int> outloopIDs, int uvChannel)
		{
			outloopIDs = null;
		}

		public void AddAllLoopIDs(ref HashSet<int> loopIDs, int uvChannel)
		{
		}

		public void AddAllPrevUVLoopIDs(ref HashSet<int> loopIDs)
		{
		}

		public void AddAllAdjacentUVIDs(ref HashSet<int> loopIDs)
		{
		}
	}
}
