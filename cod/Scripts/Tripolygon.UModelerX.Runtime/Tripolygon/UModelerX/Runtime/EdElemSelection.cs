using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdElemSelection : ISerializationCallbackReceiver
	{
		private readonly HashSet<int> vertexIDs;

		private readonly HashSet<int> edgeIDs;

		private readonly HashSet<int> faceIDs;

		private readonly HashSet<int> loopIDs;

		private readonly HashSet<int> uvIDs;

		private readonly HashSet<int> sharedUVIDs;

		private readonly HashSet<int> sharedLoopIDs;

		private HashSet<int> duplicateLoopIDs;

		private readonly HashSet<int> uvFaceFilterIDs;

		private Dictionary<int, float> softSelectionWeightVertexIDs;

		private HashSet<int> affectSoftSelectionEdgeIDs;

		private HashSet<int> affectSoftSelectionFaceIDs;

		private bool isDirty;

		public int SelectionVersion;

		public int HighlightVertexID;

		public int HighlightEdgeID;

		public int HighlightFaceID;

		public int HighlightUVID;

		public int HighlightUVLoopID;

		public int HighlightUVFaceID;

		public bool IsUVFaceSelection;

		public bool IsRiggingSelection;

		private readonly HashSet<int> FilterVertexIDs;

		private readonly HashSet<int> FilterEdgeIDs;

		private readonly HashSet<int> FilterFaceIDs;

		public int UVMaterial;

		[SerializeField]
		private int uvChannel;

		private bool SyncSerialize;

		[SerializeField]
		private List<int> serializeVertexIDs;

		[SerializeField]
		private List<int> serializeEdgeIDs;

		[SerializeField]
		private List<int> serializeFaceIDs;

		private UModelerXEditableMesh modeler;

		private bool updateSharedUV;

		private EdMesh edMesh;

		protected HashSet<int> VertexIDs
		{
			get
			{
				return null;
			}
		}

		protected HashSet<int> EdgeIDs
		{
			get
			{
				return null;
			}
		}

		protected HashSet<int> FaceIDs
		{
			get
			{
				return null;
			}
		}

		public HashSet<int> UVFaceFilterIDs
		{
			get
			{
				return null;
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

		public EdMeshElemType MainElemType { get; set; }

		public ref readonly HashSet<int> SelectedUVIDs
		{
			get
			{
				throw null;
			}
		}

		public ref readonly HashSet<int> SelectedLoopIDs
		{
			get
			{
				throw null;
			}
		}

		public ref readonly HashSet<int> SelectedSharedUVIDs
		{
			get
			{
				throw null;
			}
		}

		public ref readonly HashSet<int> SelectedSharedLoopIDs
		{
			get
			{
				throw null;
			}
		}

		public ref readonly HashSet<int> SelectedDuplicateLoopIDs
		{
			get
			{
				throw null;
			}
		}

		public Dictionary<int, float> SoftSelectionWeightVertexIDs
		{
			get
			{
				return null;
			}
		}

		public HashSet<int> AffectSoftSelectionEdgeIDs
		{
			get
			{
				return null;
			}
		}

		public HashSet<int> AffectSoftSelectionFaceIDs
		{
			get
			{
				return null;
			}
		}

		public static event EventHandler SelectionChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void OnUVChannelChanged()
		{
		}

		public virtual void SetModeler(UModelerXEditableMesh inModeler)
		{
		}

		public UModelerXEditableMesh GetModeler()
		{
			return null;
		}

		public virtual int GetCurrentMaterialIndex()
		{
			return 0;
		}

		public void SetDirty()
		{
		}

		public virtual EdMesh GetEdMesh()
		{
			return null;
		}

		public void SetEdMesh(EdMesh edMesh)
		{
		}

		public void UpdateSelection()
		{
		}

		private void InvalidateUV()
		{
		}

		public void CopySelection(EdElemSelection destSelection)
		{
		}

		public void CopyHightlight(EdElemSelection destSelection)
		{
		}

		public EdElemSelection Clone(EdElemSelection destSelection = null)
		{
			return null;
		}

		public void SelectVertex(int vertexID)
		{
		}

		public void SelectEdge(int edgeID)
		{
		}

		public void SelectFace(int faceID)
		{
		}

		public void SelectFaces(int[] faceIDs)
		{
		}

		public void SelectVertexUV(int vertexID)
		{
		}

		public void SelectEdgeUV(int edgeID)
		{
		}

		public void SelectFaceUV(int faceID)
		{
		}

		public void SelectUV(int uvID)
		{
		}

		public void DeselectVertex(int vertexID)
		{
		}

		public void DeselectEdge(int edgeID)
		{
		}

		public void DeselectFace(int faceID)
		{
		}

		public void DeselectVertexUV(int vertexID)
		{
		}

		public void DeselectEdgeUV(int edgeID)
		{
		}

		public void DeselectFaceUV(int faceID)
		{
		}

		public void DeselectUV(int uvID)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public bool IsIdentical(EdMeshElemType elemType, int elemID)
		{
			return false;
		}

		public Vector3 CalculateCenterPos()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public Vector2 CalculateCenterUV()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public AABB CalculateAABB()
		{
			return default(AABB);
		}

		public AABB CalculateUVAABB()
		{
			return default(AABB);
		}

		public Vector3 GetLastElementPos()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public void DeselectAll()
		{
		}

		public bool ContainsVertex(int vertexID)
		{
			return false;
		}

		public bool ContainsEdge(int edgeID)
		{
			return false;
		}

		public bool ContainsFace(int faceID)
		{
			return false;
		}

		public bool ContainsUV(int uvID)
		{
			return false;
		}

		public bool ContainsSharedUV(int sharedUVID)
		{
			return false;
		}

		public bool ContainsVertices(int[] inVertexIDs)
		{
			return false;
		}

		public bool ContainsEdges(int[] inEdgeIDs)
		{
			return false;
		}

		public bool ContainsFaces(int[] inFaceIDs)
		{
			return false;
		}

		public bool ContainsUVs(int[] inUVIDs)
		{
			return false;
		}

		public bool ContainsSharedUVs(int[] inSharedUVIDs)
		{
			return false;
		}

		public List<int> GetSelectedVertexIDs()
		{
			return null;
		}

		public List<int> GetSelectedEdgeIDs()
		{
			return null;
		}

		public List<int> GetSelectedFaceIDs()
		{
			return null;
		}

		public List<int> GetSelectedUVIDs()
		{
			return null;
		}

		public List<int> GetSelectedLoopIDs()
		{
			return null;
		}

		public List<int> GetSelectedUVFaceIDs()
		{
			return null;
		}

		public List<int> GetSelectedUVIslandIDs()
		{
			return null;
		}

		public List<int> GetSelectedSharedUVIDs()
		{
			return null;
		}

		public List<int> GetSelectedSharedLoopIDs()
		{
			return null;
		}

		public List<int> GetHistoryFaceIDs()
		{
			return null;
		}

		public Dictionary<int, float> GetSoftSelectedDistance()
		{
			return null;
		}

		public void ClearSelectedIDs()
		{
		}

		public void ClearSoftSelectedVertexIDs()
		{
		}

		public void SelectVertexOnly(int vertexID)
		{
		}

		public void SelectEdgeOnly(int edgeID)
		{
		}

		public void SelectFaceOnly(int faceID)
		{
		}

		public void SelectUVOnly(int uvID)
		{
		}

		public void SelectLoopOnly(int loopID)
		{
		}

		public void SelectElements(IEnumerable<int> faceIDs)
		{
		}

		private void UpdateSharedUV()
		{
		}

		public void DeselectVertexOnly(int vertexID)
		{
		}

		public void DeselectEdgeOnly(int edgeID)
		{
		}

		public void DeselectFaceOnly(int faceID)
		{
		}

		public void DeselectUVOnly(int uvID)
		{
		}

		private void DeselectLoopOnly(int loopID)
		{
		}

		public bool UpdateSoftSelection(bool isSoftSelection, AnimationCurve softSelectionCurve, float selectionRange)
		{
			return false;
		}

		public void UpdateSoftSelectionFaceEdge()
		{
		}

		public void SyncUVToLoop()
		{
		}

		public void SyncLoopToUV()
		{
		}

		public void SyncLoopToFace()
		{
		}

		public void SyncUVSelectionToMesh(HashSet<int> loopHash)
		{
		}

		public void SyncMeshToUVSelection()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public void OnBeforeSerialize()
		{
		}

		private int CountSelectedEdgesAroundVertex(int vertexID)
		{
			return 0;
		}

		private int CountSelectedFacesAroundEdge(int edgeID)
		{
			return 0;
		}

		public void SetHighlightVertexID(int vertexID = -1)
		{
		}

		public void SetHighlightEdgeID(int edgeID = -1)
		{
		}

		public void SetHighlightFaceID(int faceID = -1)
		{
		}

		public void SetHighlightUVID(int uvID = -1)
		{
		}

		public void SetHighlightUVLoopID(int loopID = -1)
		{
		}

		public void SetHighlightUVFaceID(int faceID = -1)
		{
		}

		private void DeserializeSelection(EdMesh edMesh)
		{
		}

		protected virtual void OnSelectionChanged(EventArgs e)
		{
		}
	}
}
