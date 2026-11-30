using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class EditorMeshes
	{
		public enum EditorMeshIndex
		{
			Vertex = 0,
			Edge = 1,
			Face = 2,
			UVVertex = 3,
			UVEdge = 4,
			UVFace = 5,
			PaintingMesh = 6,
			AllOverlayMeshCount = 7
		}

		[Flags]
		public enum DrawMode
		{
			None = 0,
			Vertex = 1,
			Edge = 2,
			Face = 4
		}

		private struct SectorEdge
		{
			public int edgeID;

			public int edgeNextID;

			public int loopID;

			public int loopNextID;

			public int anotherUVID;

			public int anotherNextUVID;
		}

		private class EdgeJoint
		{
			private Dictionary<int, int> parentJoint;

			private Dictionary<int, List<SectorEdge>> groupSectorEdges;

			public void Clear()
			{
			}

			public int Find(int x)
			{
				return 0;
			}

			public void Union(SectorEdge pairData)
			{
			}

			public Dictionary<int, List<SectorEdge>> GetGroupedPairs()
			{
				return null;
			}

			public Dictionary<int, List<SectorEdge>> GetGroupedPairsSorted()
			{
				return null;
			}
		}

		public float WireframeThick;

		public float SelectedWireframeThick;

		public Color EdgeColor;

		public Color VertexColor;

		public Color HighlightColor;

		public Color SelectedColor;

		public Color SeamColor;

		public Color SharpEdgeColor;

		public float VertexOverlaySize;

		public bool SoftSelection;

		public bool DisplayUVSeam;

		public bool DisplaySharpEdge;

		public bool ApplyAnimation;

		public bool HideEdge;

		public bool HideVertex;

		public bool XRayMode;

		public Color UVVertexColor;

		public Color UVEdgeColor;

		public Color UVFaceColor;

		public Color UVSelectedColor;

		public Color UVHighlitedColor;

		public Color UVSeamColor;

		public Color UVSharedColor;

		public float UVWireframeThickness;

		public float UVSelectedWireframeThickness;

		public float UVVertexOverlaySize;

		private EditorMesh[] editorMeshes;

		private ComputeMesh computeMesh;

		public bool isInitialize;

		private DrawMode drawMode;

		private DrawMode highlightMode;

		public DrawMode softSelectionMode;

		private DrawMode uvDrawMode;

		private DrawMode uvHighlightMode;

		private EdMesh edMesh;

		private EdElemSelection edElemSelection;

		private static EdElemSelection nullSelection;

		public void Init()
		{
		}

		public void Destroy()
		{
		}

		public EditorMesh GetEditorMesh(EditorMeshIndex editorIndex)
		{
			return null;
		}

		public ComputeMesh GetComputePickingMesh(EdElemSelection edElemSelection)
		{
			return default(ComputeMesh);
		}

		private Color SoftSelectionColor(float weight, float alpha)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}

		private Color32 SoftSelectionColor32(float weight, float alpha)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color32);
		}

		public void SetOverlaySettings(Color vertexColor, Color edgeColor, Color highlightColor, Color selectedColor, Color seamColor, Color sharpEdgeColor, float wireframeThick, float selectedWireframeThick, float vertexOverlaySize, bool softSelection, bool displayUVSeam, bool displaySharpEdge, bool applyAnimation)
		{
		}

		public void SetUVOverlaySettings(Color uvVertexColor, Color uvEdgeColor, Color uvFaceColor, Color uvSelectedColor, Color uvHighlitedColor, Color uvSeamColor, Color uvSharedColor, float uvWireframeThickness, float uvSelectedWireframeThickness, float uvVertexOverlaySize)
		{
		}

		private void ResetSelectVersion()
		{
		}

		private void ResetVersion(EdBuildHint edBuildHint)
		{
		}

		internal void SetMode(DrawMode drawMode, DrawMode highlightMode = DrawMode.None)
		{
		}

		internal void SetSoftSelection(DrawMode softSelection = DrawMode.Vertex | DrawMode.Edge | DrawMode.Face)
		{
		}

		internal void ReplaceMode(DrawMode addDrawMode, DrawMode removeDrawMode)
		{
		}

		internal void SetUVMode(DrawMode drawMode, DrawMode highlightMode)
		{
		}

		public void Build(EdMesh edMesh, EdElemSelection edElemSelection)
		{
		}

		public void Build()
		{
		}

		public void BuildVertex(EdMesh edMesh, EdElemSelection edElemSelection)
		{
		}

		public void BuildEdge(EdMesh edMesh, EdElemSelection edElemSelection)
		{
		}

		public void BuildFace(EdMesh edMesh, EdElemSelection edElemSelection)
		{
		}

		public void BuildUVVertex(EdMesh edMesh, EdElemSelection edElemSelection)
		{
		}

		public void BuildUVEdge(EdMesh edMesh, EdElemSelection edElemSelection)
		{
		}

		public void BuildUVFace(EdMesh edMesh, EdElemSelection edElemSelection)
		{
		}

		public void Render(Matrix4x4 tm, EdMesh edMesh, EdElemSelection edElemSelection, bool backFaceFlag = false, bool xrayMode = false)
		{
		}

		private void DrawVertex(Matrix4x4 transformMatrix)
		{
		}

		private void DrawEdge(Matrix4x4 transformMatrix)
		{
		}

		private void DrawFace(Matrix4x4 transformMatrix, bool backFaceFlag, bool xrayMode)
		{
		}

		public void UVRender(Matrix4x4 tm, Rect viewPort, EdMesh edMesh, EdElemSelection edElemSelection)
		{
		}

		public void UVPaintingRender(Matrix4x4 transformMatrix, Rect viewPort, EdMesh edMesh, Color edgeColor, float toolbarHeight, float thickness)
		{
		}

		private void DrawUVVertex(Matrix4x4 transformMatrix, Rect viewPort)
		{
		}

		private void DrawUVEdge(Matrix4x4 transformMatrix, Rect viewPort)
		{
		}

		private void DrawUVPaintingEdge(Matrix4x4 transformMatrix, Rect viewPort, Color edgeColor, float toolbarHeight, float thickness)
		{
		}

		private void DrawUVFace(Matrix4x4 transformMatrix)
		{
		}

		private void BuildUVVersionChecker(EditorMesh editorMesh, EdElemSelection edElemSelection, int highlightID, out EdBuildHint hint, out bool updateSelection, out bool updateHightlight, out int selectedMaterial)
		{
			hint = default(EdBuildHint);
			updateSelection = default(bool);
			updateHightlight = default(bool);
			selectedMaterial = default(int);
		}

		private void BuildUVVertex(EdMesh edMesh, EditorMesh editorVertexMesh, EdElemSelection edElemSelection)
		{
		}

		private void BuildUVVertexGeometry(EdMesh edMesh, EditorMesh editorVertexMesh, EdElemSelection edElemSelection)
		{
		}

		private void BuildUVEdge(EdMesh edMesh, EditorMesh editorEdgeMesh, EdElemSelection edElemSelection)
		{
		}

		private void BuildUVEdgeGeometry(EdMesh edMesh, EditorMesh editorEdgeMesh, EdElemSelection edElemSelection)
		{
		}

		private void BuildUVFace(EdMesh edMesh, EditorMesh editorUVFaceMesh, EdElemSelection edElemSelection)
		{
		}

		private static bool UpdateAnimationOverlay(EdBuildHint hint)
		{
			return false;
		}

		private void BuildVertex(EdMesh edMesh, EditorMesh editorVertexMesh, EdElemSelection edElemSelection)
		{
		}

		private void BuildVertexGeometry(EdMesh edMesh, EditorMesh editorVertexMesh, EdElemSelection edElemSelection)
		{
		}

		private void BuildEdge(EdMesh edMesh, EditorMesh editorEdgeMesh, EdElemSelection edElemSelection, bool hideEdgeSelection)
		{
		}

		private void BuildEdgeGeometry(EdMesh edMesh, EditorMesh editorEdgeMesh, EdElemSelection edElemSelection, bool hideEdgeSelection)
		{
		}

		private void BuildFace(EdMesh edMesh, EditorMesh editorFaceMesh, EdElemSelection edElemSelection)
		{
		}

		public Mesh GetPaintingMesh(EdMesh edMesh, EdElemSelection edElemSelection)
		{
			return null;
		}

		private void BuildPaintingMeshChecker(EditorMesh editorMesh, EdElemSelection edElemSelection, out EdBuildHint hint, out bool updateUVChannel, out int selectedMaterial)
		{
			hint = default(EdBuildHint);
			updateUVChannel = default(bool);
			selectedMaterial = default(int);
		}

		private void BuildPaintingMesh(EdMesh edMesh, EditorMesh editorPaintingMesh, EdElemSelection edElemSelection)
		{
		}

		private Vector2Int UVToVector2Integer(Vector2 origin, float multiplier = 100000f)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}
	}
}
