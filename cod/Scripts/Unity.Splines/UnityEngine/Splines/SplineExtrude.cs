using System;
using System.Collections.Generic;

namespace UnityEngine.Splines
{
	[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
	[AddComponentMenu("Splines/Spline Extrude")]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.splines@latest/index.html?subfolder=/manual/extrude-component.html")]
	[ExecuteAlways]
	public class SplineExtrude : MonoBehaviour
	{
		private const string k_HelpUrl = "https://docs.unity3d.com/Packages/com.unity.splines@latest/index.html?subfolder=/manual/extrude-component.html";

		[SerializeField]
		[Tooltip("The Spline to extrude.")]
		private SplineContainer m_Container;

		[SerializeField]
		[Tooltip("The mesh that should be extruded. If none, a temporary mesh will be created.")]
		private Mesh m_TargetMesh;

		[SerializeField]
		[Tooltip("Enable to regenerate the extruded mesh when the target Spline is modified. Disable this option if the Spline will not be modified at runtime.")]
		private bool m_RebuildOnSplineChange;

		[SerializeField]
		[Tooltip("The maximum number of times per-second that the mesh will be rebuilt.")]
		private int m_RebuildFrequency;

		[SerializeField]
		[Tooltip("Automatically update any Mesh, Box, or Sphere collider components when the mesh is extruded.")]
		private bool m_UpdateColliders;

		[SerializeField]
		[Tooltip("The number of sides that comprise the radius of the mesh.")]
		private int m_Sides;

		[SerializeField]
		[Tooltip("The number of edge loops that comprise the length of one unit of the mesh. The total number of sections is equal to \"Spline.GetLength() * segmentsPerUnit\".")]
		private float m_SegmentsPerUnit;

		[SerializeField]
		[Tooltip("Indicates if the start and end of the mesh are filled. When the target Spline is closed or when the profile of the shape to extrude is concave, this setting is ignored.")]
		private bool m_Capped;

		[SerializeField]
		[Tooltip("The radius of the extruded mesh.")]
		private float m_Radius;

		[SerializeField]
		[Tooltip("The section of the Spline to extrude.")]
		private Vector2 m_Range;

		[SerializeField]
		[Tooltip("Set true to reverse the winding order of vertices so that the face normals are inverted.")]
		private bool m_FlipNormals;

		private Mesh m_Mesh;

		private float m_NextScheduledRebuild;

		private float m_AutosmoothAngle;

		private bool m_RebuildRequested;

		private bool m_CanCapEnds;

		[SerializeReference]
		private IExtrudeShape m_Shape;

		internal static readonly string k_EmptyContainerError;

		internal bool CanCapEnds
		{
			get
			{
				return false;
			}
		}

		internal IExtrudeShape Shape
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Obsolete("Use Container instead.", false)]
		public SplineContainer container
		{
			get
			{
				return null;
			}
		}

		public SplineContainer Container
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Obsolete("Use RebuildOnSplineChange instead.", false)]
		public bool rebuildOnSplineChange
		{
			get
			{
				return false;
			}
		}

		public bool RebuildOnSplineChange
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[Obsolete("Use RebuildFrequency instead.", false)]
		public int rebuildFrequency
		{
			get
			{
				return 0;
			}
		}

		public int RebuildFrequency
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[Obsolete("Use Sides instead.", false)]
		public int sides
		{
			get
			{
				return 0;
			}
		}

		public int Sides
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[Obsolete("Use SegmentsPerUnit instead.", false)]
		public float segmentsPerUnit
		{
			get
			{
				return 0f;
			}
		}

		public float SegmentsPerUnit
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[Obsolete("Use Capped instead.", false)]
		public bool capped
		{
			get
			{
				return false;
			}
		}

		public bool Capped
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		[Obsolete("Use Radius instead.", false)]
		public float radius
		{
			get
			{
				return 0f;
			}
		}

		public float Radius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[Obsolete("Use Range instead.", false)]
		public Vector2 range
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public Vector2 Range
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

		public bool FlipNormals
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Mesh targetMesh
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Obsolete("Use Spline instead.", false)]
		public Spline spline
		{
			get
			{
				return null;
			}
		}

		public Spline Spline
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<Spline> Splines
		{
			get
			{
				return null;
			}
		}

		internal void Reset()
		{
		}

		private bool IsNullOrEmptyContainer()
		{
			return false;
		}

		internal void SetSplineContainerOnGO()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnSplineChanged(Spline spline, int knotIndex, SplineModification modificationType)
		{
		}

		private void Update()
		{
		}

		private void EnsureMeshExists()
		{
		}

		private void CleanupMesh()
		{
		}

		public void Rebuild()
		{
		}

		private void AutosmoothNormals()
		{
		}

		internal Mesh CreateMeshAsset()
		{
			return null;
		}
	}
}
