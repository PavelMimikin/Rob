using System;
using System.Collections.Generic;
using System.Text;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RemoveDuplicatesMeshShelfCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
	{
		private List<int> duplicateFaceIDs;

		private Dictionary<int, int> duplicateToKeptEdge;

		public override EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		void IEdMeshShelfExecutor.InitailizeShelf()
		{
		}

		void IEdMeshShelfExecutor.KillElement()
		{
		}

		void IEdMeshShelfExecutor.CreateElement()
		{
		}

		void IEdMeshShelfExecutor.ModifyElement()
		{
		}

		private static void MoveLoopToEdge(EdMesh edMesh, int loopID, EdEdgeHelper dupEdge, int newEdgeID)
		{
		}

		private static List<int> FindDuplicateFaceIDs(EdMesh edMesh)
		{
			return null;
		}

		private static string BuildCanonicalSignature(List<string> elements, StringBuilder sb)
		{
			return null;
		}

		private static Dictionary<int, int> FindDuplicateEdgePairs(EdMesh edMesh)
		{
			return null;
		}
	}
}
