using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public struct EdElemPoolIDMapper
	{
		public readonly Dictionary<int, int> VertexIDMapper;

		public readonly Dictionary<int, int> EdgeIDMapper;

		public readonly Dictionary<int, int> LoopIDMapper;

		public readonly Dictionary<int, int> FaceIDMapper;

		public readonly Dictionary<int, int> FaceHoleIDMapper;

		public readonly Dictionary<int, int> UVIDMapper;

		public EdElemPoolIDMapper(Dictionary<int, int> inVertexIDMapper, Dictionary<int, int> inEdgeIDMapper, Dictionary<int, int> inLoopIDMapper, Dictionary<int, int> inFaceIDMapper, Dictionary<int, int> inFaceHoleIDMapper, Dictionary<int, int> inUVIDMapper)
		{
			VertexIDMapper = null;
			EdgeIDMapper = null;
			LoopIDMapper = null;
			FaceIDMapper = null;
			FaceHoleIDMapper = null;
			UVIDMapper = null;
		}
	}
}
