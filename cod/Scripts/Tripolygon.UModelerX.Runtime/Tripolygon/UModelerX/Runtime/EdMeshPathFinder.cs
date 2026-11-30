using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class EdMeshPathFinder
	{
		private struct Node
		{
			public int elemID;

			public int parentID;

			public int gScore;

			public int hScore;

			public int fScore
			{
				get
				{
					return 0;
				}
			}
		}

		public delegate bool EdgeCheckerDelegate(EdEdgeHelper edge);

		private int startID;

		private int destID;

		private EdMeshElemType elemType;

		private List<int> resultPath;

		private EdMesh edMesh;

		private readonly Dictionary<int, Node> openDict;

		private readonly Dictionary<int, Node> closedDict;

		public EdgeCheckerDelegate EdgeChecker;

		public EdMeshPathFinder(EdMesh inEdMesh, int inStartID, int inDestID, EdMeshElemType inElemType)
		{
		}

		public void Run()
		{
		}

		private int CalcHeuristic(int elemID)
		{
			return 0;
		}

		private int PickBestCandidate()
		{
			return 0;
		}

		private void ConstructPath()
		{
		}

		private List<int> GetNeighbours(int id)
		{
			return null;
		}

		public List<int> GetResultPath()
		{
			return null;
		}
	}
}
