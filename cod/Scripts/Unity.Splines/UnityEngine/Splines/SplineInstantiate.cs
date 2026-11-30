using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine.Serialization;

namespace UnityEngine.Splines
{
	[ExecuteInEditMode]
	[AddComponentMenu("Splines/Spline Instantiate")]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.splines@latest/index.html?subfolder=/manual/instantiate-component.html")]
	public class SplineInstantiate : SplineComponent
	{
		public enum OffsetSpace
		{
			[InspectorName("Spline Element")]
			Spline = 0,
			[InspectorName("Spline Object")]
			Local = 1,
			[InspectorName("World Space")]
			World = 2,
			[InspectorName("Instantiated Object")]
			Object = 3
		}

		[Serializable]
		internal struct Vector3Offset
		{
			[Flags]
			public enum Setup
			{
				None = 0,
				HasOffset = 1,
				HasCustomSpace = 2
			}

			public Setup setup;

			public Vector3 min;

			public Vector3 max;

			public bool randomX;

			public bool randomY;

			public bool randomZ;

			public OffsetSpace space;

			public bool hasOffset
			{
				get
				{
					return false;
				}
			}

			public bool hasCustomSpace
			{
				get
				{
					return false;
				}
			}

			internal Vector3 GetNextOffset()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}

			internal void CheckMinMaxValidity()
			{
			}

			internal void CheckMinMax()
			{
			}

			internal void CheckCustomSpace(Space instanceSpace)
			{
			}
		}

		[Serializable]
		public struct InstantiableItem
		{
			[HideInInspector]
			[Obsolete("Use Prefab instead.", false)]
			public GameObject prefab;

			[FormerlySerializedAs("prefab")]
			public GameObject Prefab;

			[HideInInspector]
			[Obsolete("Use Probability instead.", false)]
			public float probability;

			[FormerlySerializedAs("probability")]
			public float Probability;
		}

		public enum Method
		{
			[InspectorName("Instance Count")]
			InstanceCount = 0,
			[InspectorName("Spline Distance")]
			SpacingDistance = 1,
			[InspectorName("Linear Distance")]
			LinearDistance = 2
		}

		public enum Space
		{
			[InspectorName("Spline Element")]
			Spline = 0,
			[InspectorName("Spline Object")]
			Local = 1,
			[InspectorName("World Space")]
			World = 2
		}

		private const string k_HelpUrl = "https://docs.unity3d.com/Packages/com.unity.splines@latest/index.html?subfolder=/manual/instantiate-component.html";

		[SerializeField]
		private SplineContainer m_Container;

		[SerializeField]
		private List<InstantiableItem> m_ItemsToInstantiate;

		[SerializeField]
		private Method m_Method;

		[SerializeField]
		private Space m_Space;

		[SerializeField]
		private Vector2 m_Spacing;

		[SerializeField]
		private AlignAxis m_Up;

		[SerializeField]
		private AlignAxis m_Forward;

		[SerializeField]
		private Vector3Offset m_PositionOffset;

		[SerializeField]
		private Vector3Offset m_RotationOffset;

		[SerializeField]
		private Vector3Offset m_ScaleOffset;

		[SerializeField]
		[HideInInspector]
		[FormerlySerializedAs("m_Instances")]
		private List<GameObject> m_DeprecatedInstances;

		private const string k_InstancesRootName = "root-";

		private GameObject m_InstancesRoot;

		private readonly List<GameObject> m_Instances;

		private bool m_InstancesCacheDirty;

		[SerializeField]
		private bool m_AutoRefresh;

		private InstantiableItem m_CurrentItem;

		private bool m_SplineDirty;

		private float m_MaxProbability;

		[SerializeField]
		private int m_Seed;

		private List<float> m_TimesCache;

		private List<float> m_LengthsCache;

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

		public InstantiableItem[] itemsToInstantiate
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Obsolete("Use InstantiateMethod instead.", false)]
		public Method method
		{
			get
			{
				return Method.InstanceCount;
			}
		}

		public Method InstantiateMethod
		{
			get
			{
				return Method.InstanceCount;
			}
			set
			{
			}
		}

		[Obsolete("Use CoordinateSpace instead.", false)]
		public Space space
		{
			get
			{
				return Space.Spline;
			}
		}

		public Space CoordinateSpace
		{
			get
			{
				return Space.Spline;
			}
			set
			{
			}
		}

		public float MinSpacing
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float MaxSpacing
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		[Obsolete("Use UpAxis instead.", false)]
		public AlignAxis upAxis
		{
			get
			{
				return AlignAxis.XAxis;
			}
		}

		public AlignAxis UpAxis
		{
			get
			{
				return AlignAxis.XAxis;
			}
			set
			{
			}
		}

		[Obsolete("Use ForwardAxis instead.", false)]
		public AlignAxis forwardAxis
		{
			get
			{
				return AlignAxis.XAxis;
			}
		}

		public AlignAxis ForwardAxis
		{
			get
			{
				return AlignAxis.XAxis;
			}
			set
			{
			}
		}

		[Obsolete("Use MinPositionOffset instead.", false)]
		public Vector3 minPositionOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Vector3 MinPositionOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		[Obsolete("Use MaxPositionOffset instead.", false)]
		public Vector3 maxPositionOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Vector3 MaxPositionOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		[Obsolete("Use PositionSpace instead.", false)]
		public OffsetSpace positionSpace
		{
			get
			{
				return OffsetSpace.Spline;
			}
		}

		public OffsetSpace PositionSpace
		{
			get
			{
				return OffsetSpace.Spline;
			}
			set
			{
			}
		}

		[Obsolete("Use MinRotationOffset instead.", false)]
		public Vector3 minRotationOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Vector3 MinRotationOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		[Obsolete("Use MaxRotationOffset instead.", false)]
		public Vector3 maxRotationOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Vector3 MaxRotationOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		[Obsolete("Use RotationSpace instead.", false)]
		public OffsetSpace rotationSpace
		{
			get
			{
				return OffsetSpace.Spline;
			}
		}

		public OffsetSpace RotationSpace
		{
			get
			{
				return OffsetSpace.Spline;
			}
			set
			{
			}
		}

		[Obsolete("Use MinScaleOffset instead.", false)]
		public Vector3 minScaleOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Vector3 MinScaleOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		[Obsolete("Use MaxScaleOffset instead.", false)]
		public Vector3 maxScaleOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Vector3 MaxScaleOffset
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		[Obsolete("Use ScaleSpace instead.", false)]
		public OffsetSpace scaleSpace
		{
			get
			{
				return OffsetSpace.Spline;
			}
		}

		public OffsetSpace ScaleSpace
		{
			get
			{
				return OffsetSpace.Spline;
			}
			set
			{
			}
		}

		internal GameObject InstancesRoot
		{
			get
			{
				return null;
			}
		}

		private Transform instancesRootTransform
		{
			get
			{
				return null;
			}
		}

		internal List<GameObject> instances
		{
			get
			{
				return null;
			}
		}

		private float maxProbability
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int Seed
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void UndoRedoPerformed()
		{
		}

		private void OnValidate()
		{
		}

		private void EnsureItemsValidity()
		{
		}

		private void CheckChildrenValidity()
		{
		}

		private void ValidateSpacing()
		{
		}

		private void ValidateAxis()
		{
		}

		internal void SetSplineDirty(Spline spline)
		{
		}

		private void InitContainer()
		{
		}

		public void Clear()
		{
		}

		public void SetDirty()
		{
		}

		private void TryClearCache()
		{
		}

		private void ClearDeprecatedInstances()
		{
		}

		public void Randomize()
		{
		}

		private void AssigneNewSeed()
		{
		}

		private void Update()
		{
		}

		public void UpdateInstances()
		{
		}

		private bool SpawnPrefab(int index)
		{
			return false;
		}

		private void GetCustomSpaceAxis(OffsetSpace space, float3 splineUp, float3 direction, Transform instanceTransform, out float3 customUp, out float3 customForward)
		{
			customUp = default(float3);
			customForward = default(float3);
		}

		private int GetPrefabIndex()
		{
			return 0;
		}

		private void OnSplineChanged(Spline spline, int knotIndex, SplineModification modificationType)
		{
		}
	}
}
