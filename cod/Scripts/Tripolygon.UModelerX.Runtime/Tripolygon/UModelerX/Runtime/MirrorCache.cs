using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public class MirrorCache
	{
		private Dictionary<int, int> inputToMirroredVertex;

		private Dictionary<EdUVEdgeKey, int> newMirrorUVs;

		private Dictionary<int, int> newInnerMirrorUVs;

		public List<int> mirroredFaceVertexIDs;

		public List<int> realFaceVertexIDs;

		public List<int> mirroredFaceUVIDs;

		public List<int> realFaceUVIDs;

		public Dictionary<int, int> inputToMirroredEdgeVertex;

		public List<int> removeFaces;

		public Dictionary<int, int> InputToMirroredVertex
		{
			get
			{
				return null;
			}
		}

		public Dictionary<EdUVEdgeKey, int> NewMirrorUVs
		{
			get
			{
				return null;
			}
		}

		public Dictionary<int, int> NewInnerMirrorUVs
		{
			get
			{
				return null;
			}
		}

		public void Clear()
		{
		}
	}
}
