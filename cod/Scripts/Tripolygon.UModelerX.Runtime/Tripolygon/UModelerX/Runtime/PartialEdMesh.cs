using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class PartialEdMesh
	{
		public List<EdVertex> Vertices;

		public List<EdElemHeader> VertexHeaders;

		public List<Vector3> Positions;

		public List<BoneWeight> BoneWeights;

		public List<Color> Colors;

		public List<EdEdge> Edges;

		public List<EdElemHeader> EdgeHeaders;

		public List<EdLoop> Loops;

		public List<EdLoopNormal> LoopNormals;

		public List<EdElemHeader> LoopHeaders;

		public List<int>[] LoopsMultiChannelUV;

		public List<EdFace> Faces;

		public List<EdElemHeader> FaceHeaders;

		public List<EdFaceHole> FaceHoles;

		public List<EdElemHeader> FaceHoleHeaders;

		public List<EdUV> UVs;

		public List<EdElemHeader> UVHeaders;

		public List<Vector2> UVCoords;

		public List<EdFaceUVParam> FaceUVParams;

		public List<EdElemHeader> FaceUVParamHeaders;

		public List<EdFaceColor> FaceColors;

		public List<EdElemHeader> FaceColorsHeaders;

		public List<EdHotspot> FaceHotspot;

		public List<EdElemHeader> FaceHotspotHeaders;

		public List<EdCustomNormal> LoopCustomNormal;

		public List<EdElemHeader> LoopCustomNormalHeaders;

		public List<EdEdgeFlag> EdgeFlag;

		public List<EdElemHeader> EdgeFlagHeaders;

		public List<EdFaceTriangulationHint> FaceTriangulationHints;

		public List<EdElemHeader> FaceTriangulationHintHeaders;

		public virtual void Clear()
		{
		}

		public virtual void AddVertex(int vertexID, EdMesh edMesh)
		{
		}

		public virtual void AddEdge(int edgeID, EdMesh edMesh)
		{
		}

		public virtual void AddLoop(int loopID, EdMesh edMesh)
		{
		}

		public virtual void AddFace(int faceID, EdMesh edMesh)
		{
		}

		public virtual void AddFaceHole(int faceHoleID, EdMesh edMesh)
		{
		}

		public virtual void AddUV(int uvID, EdMesh edMesh)
		{
		}

		public virtual void Restore(EdMesh edMesh)
		{
		}
	}
}
