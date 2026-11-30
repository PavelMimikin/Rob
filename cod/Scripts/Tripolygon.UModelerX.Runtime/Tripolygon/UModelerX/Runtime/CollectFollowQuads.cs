using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class CollectFollowQuads
	{
		private readonly EdMesh edMesh;

		private readonly int startFaceID;

		private readonly int uvChannel;

		private List<HashSet<int>> collectedFaceIDs;

		public List<HashSet<int>> CollectedFaceIDs
		{
			get
			{
				return null;
			}
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public CollectFollowQuads(EdMesh inEdMesh, int inFaceID, int uvChannel)
		{
		}

		private void Reset()
		{
		}

		public void Collect(IEnumerable<int> selectedFaces, bool isUnwrapped)
		{
		}

		public void AlignQuad()
		{
		}

		public void AlignQuadUnwrap()
		{
		}

		private HashSet<int> CollectQuad(int inFaceID, ref HashSet<int> alreadyCollected, ref HashSet<int> nextFaces)
		{
			return null;
		}

		private HashSet<int> CollectUnwrapQuad(int inFaceID, ref HashSet<int> alreadyCollected, ref HashSet<int> nextFaces)
		{
			return null;
		}
	}
}
