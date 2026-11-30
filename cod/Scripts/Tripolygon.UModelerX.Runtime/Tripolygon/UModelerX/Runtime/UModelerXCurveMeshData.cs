using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UModelerXCurveMeshData : INotifyPropertyChanged
	{
		private readonly PropertiesObject obj;

		[SerializeField]
		private CurveMeshType curveMeshType;

		[SerializeField]
		private CurveMeshType curveBaseType;

		[SerializeField]
		private List<CurveMeshType> curveLineType;

		[SerializeField]
		private bool closed;

		[SerializeField]
		private CurveMeshSubdivideType subdivideType;

		[SerializeField]
		private int subdivideSegmentCount;

		[SerializeField]
		private float subdivideSegmentLength;

		[SerializeField]
		private CurveMeshProfileType profileType;

		[SerializeField]
		private float profileDiscThickness;

		[SerializeField]
		private int profileDiscResolution;

		[SerializeField]
		private bool volumeCap;

		[SerializeField]
		private bool volumeSmoothSurface;

		[SerializeField]
		private bool volumeFlip;

		[SerializeField]
		private float volumeScale;

		[SerializeField]
		private float volumeTaper;

		[SerializeField]
		private float volumeRotation;

		[SerializeField]
		private float volumeTwist;

		[SerializeField]
		private UModelerXCurveMesh profileCurveObject;

		[SerializeField]
		private int profileCurveMeshResolution;

		[SerializeField]
		private Mesh profileMesh;

		[SerializeField]
		private GameObject profileAsset;

		[SerializeField]
		private CurveMeshProfileMeshDirection profileMeshDirection;

		[SerializeField]
		private bool profileMeshDeformation;

		[SerializeField]
		private bool profileMeshArrayCountAuto;

		[SerializeField]
		private int profileMeshArrayCount;

		[SerializeField]
		private float profileMeshSpacing;

		[SerializeField]
		private List<Vector2> profilePoints;

		[SerializeField]
		private List<Vector3> pointPosition;

		[SerializeField]
		private List<Quaternion> pointRotation;

		[SerializeField]
		private List<Vector3> pointScale;

		[SerializeField]
		private List<Vector3> controlPosition;

		[SerializeField]
		private UMXCurveMeshUVData uvData;

		[SerializeField]
		private List<Material> materials;

		public Vector3[] drawUp;

		public Vector3[] drawDir;

		public Vector3[] drawRight;

		private static int maxSegmentCount;

		private static int maxDiscResolution;

		public CurveMeshType curveMeshOldType
		{
			get
			{
				return CurveMeshType.Line;
			}
		}

		public CurveMeshType BaseLineType
		{
			get
			{
				return CurveMeshType.Line;
			}
			set
			{
			}
		}

		public List<CurveMeshType> CurveLineType
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool Closed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public CurveMeshSubdivideType SubdivideType
		{
			get
			{
				return CurveMeshSubdivideType.Segment;
			}
			set
			{
			}
		}

		public int SubdivideSegmentCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float SubdivideSegmentLength
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public CurveMeshProfileType ProfileType
		{
			get
			{
				return CurveMeshProfileType.Point;
			}
			set
			{
			}
		}

		public int ProfileDiscResolution
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool VolumeCap
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool VolumeSmoothSurface
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool VolumeFlip
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float VolumeScale
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float VolumeTaper
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float VolumeRotation
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float VolumeTwist
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public UModelerXCurveMesh ProfileCurveObject
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Mesh ProfileMesh
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public GameObject ProfileAsset
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public CurveMeshProfileMeshDirection ProfileMeshDirection
		{
			get
			{
				return CurveMeshProfileMeshDirection.PositiveX;
			}
			set
			{
			}
		}

		public bool ProfileMeshDeformation
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int ProfileCurveMeshResolution
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool ProfileMeshArrayCountAuto
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int ProfileMeshArrayCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float ProfileMeshSpacing
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public UMXCurveMeshUVData UVData
		{
			get
			{
				return default(UMXCurveMeshUVData);
			}
			set
			{
			}
		}

		public List<Material> Materials
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public List<Vector3> PointPosition
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public List<Quaternion> PointRotation
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public List<Vector3> PointScale
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public List<Vector3> ControlPosition
		{
			get
			{
				return null;
			}
		}

		public List<Vector2> ProfilePoints
		{
			get
			{
				return null;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged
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

		public void InvokePropertyChangedEvent(string propertyName)
		{
		}

		public void SetBaseType(CurveMeshType baseType)
		{
		}

		public void SetLineType(IList<CurveMeshType> lineTypes)
		{
		}

		public void SetPoints(IList<Vector3> points, IList<Quaternion> rotation, IList<Vector3> scale, IList<Vector3> control)
		{
		}

		public void SetPointPosition(IList<Vector3> points)
		{
		}

		public void ResetPointRotation()
		{
		}

		public void ResetPointScale()
		{
		}

		public void SetPolygon(IList<Vector2> points)
		{
		}

		public static Vector3 CatmullRom(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, float t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 CubicBezier(Vector3 p1, Vector3 c1, Vector3 p2, Vector3 c2, float t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 QuadrarticBezier(Vector3 p1, Vector3 c, Vector3 p2, float t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 QuadraticSpline(Vector3 p0, Vector3 p1, Vector3 p2, float t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private static float Lean(Vector3 va, Vector3 vb, Vector3 right)
		{
			return 0f;
		}

		public void ResetControlPoint()
		{
		}

		private void ResetClosed(bool closed)
		{
		}

		public void TranslatePoint(int idx, Vector3 dv)
		{
		}

		public void SetPointPosition(int idx, Vector3 pos)
		{
		}

		public void SetPointRotation(int idx, Vector3 rotation)
		{
		}

		public void SetPointScale(int idx, Vector3 scale)
		{
		}

		public int PairControlIndex(int controlPoint)
		{
			return 0;
		}

		public int ControlPositionIndex(int control_idx)
		{
			return 0;
		}

		public void TranslateControlPoint(int index, Vector3 translate)
		{
		}

		public void RemovePoint(int index)
		{
		}

		public void InsertPoint(int index, Vector3 position, CurveMeshType curveMeshType)
		{
		}

		public Vector3 GetPoint(int index, float t)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private Vector3[] CalcPath()
		{
			return null;
		}

		private float Length(int idx1, int idx2)
		{
			return 0f;
		}

		private static Vector3 Up(Vector3 v1, Vector3 v2, Vector3 prev)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public Vector3[] GetPoints()
		{
			return null;
		}

		private void BuildSpace(IList<Vector3> points, out Vector3[] xSpace, out Vector3[] ySpace, bool closed)
		{
			xSpace = null;
			ySpace = null;
		}

		private Mesh CreateProfiledCurveMesh(Mesh resultMesh, IList<Vector2> side, IList<Vector3> points, IList<Vector3> scale, IList<Quaternion> rotation, bool cap, bool flatnormal, bool looped)
		{
			return null;
		}

		private static int FindIndex(float pos, float[] idx)
		{
			return 0;
		}

		private Mesh CreateCurvedMesh(Mesh sourceMesh, Mesh resultMesh, int meshcount, Matrix4x4 tm, IList<Vector3> points, IList<Vector3> scale, IList<Quaternion> rotation, float spacing)
		{
			return null;
		}

		public Mesh CreateMesh(Mesh mesh)
		{
			return null;
		}

		private static Vector2[] BestPlaneProjection(IList<Vector3> vertices, int resolution, bool closed)
		{
			return null;
		}

		private static float[] CalculateOffset(IList<Vector3> vertices)
		{
			return null;
		}

		private static Vector3[] ResampleVertices(IList<Vector3> vertices, float[] offset, float pathLength, int maxvertices, bool closed)
		{
			return null;
		}

		public static int[] Triangulate(IList<Vector2> points, bool ccw)
		{
			return null;
		}

		public static int[] Triangulate(IList<Vector2> points, List<int> polygon)
		{
			return null;
		}

		private static bool CheckPointInOrOnTriangle(Vector2 a, Vector2 b, Vector2 c, Vector2 p)
		{
			return false;
		}

		private static int VectorSign(Vector2 P, Vector2 A, Vector2 B)
		{
			return 0;
		}

		public static bool IsPointInTriangle(Vector2 P, Vector2 A, Vector2 B, Vector2 C)
		{
			return false;
		}

		private static bool IsPointOnLineSegment(Vector2 P, Vector2 A, Vector2 B)
		{
			return false;
		}
	}
}
