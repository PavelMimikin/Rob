using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public struct EdFaceHoleHelper
	{
		private readonly EdMesh edMesh;

		private readonly int holeID;

		public bool IsAlive
		{
			get
			{
				return false;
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

		public EdFaceHoleHelper(EdMesh inEdMesh, int inHoleID)
		{
			edMesh = null;
			holeID = 0;
		}

		public EdFaceHole GetFaceHole()
		{
			return default(EdFaceHole);
		}

		public int[] GetLoopList()
		{
			return null;
		}

		public void GetVertexList(List<int> faceHoleVertexIDs)
		{
		}

		public void GetUVList(int uvChannel, List<int> faceHoleUVIDs)
		{
		}

		public void SetFaceID(int faceID)
		{
		}

		public int GetFaceID()
		{
			return 0;
		}

		public void SetEntryLoopID(int entryLoopID)
		{
		}

		public int GetEntryLoopID()
		{
			return 0;
		}

		public void SetNextHoleID(int holeID)
		{
		}

		public int GetNextHoleID()
		{
			return 0;
		}

		public void SetPrevHoleID(int holeID)
		{
		}

		public int GetPrevHoleID()
		{
			return 0;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
