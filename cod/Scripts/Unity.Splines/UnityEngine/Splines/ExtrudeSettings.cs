using Unity.Mathematics;

namespace UnityEngine.Splines
{
	public struct ExtrudeSettings<T> where T : IExtrudeShape
	{
		private const int k_SegmentsMin = 2;

		private const int k_SegmentsMax = 4096;

		private const float k_RadiusMin = 1E-05f;

		private const float k_RadiusMax = 10000f;

		[SerializeField]
		private T m_Shape;

		[SerializeField]
		private bool m_CapEnds;

		[SerializeField]
		private bool m_FlipNormals;

		[SerializeField]
		private int m_SegmentCount;

		[SerializeField]
		private float m_Radius;

		[SerializeField]
		private Vector2 m_Range;

		public int SegmentCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool CapEnds
		{
			get
			{
				return false;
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

		public float2 Range
		{
			get
			{
				return default(float2);
			}
			set
			{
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

		public T Shape
		{
			get
			{
				return default(T);
			}
			set
			{
			}
		}

		internal int sides
		{
			get
			{
				return 0;
			}
		}

		internal bool wrapped
		{
			get
			{
				return false;
			}
		}

		internal bool DoCapEnds<K>(K spline) where K : ISpline
		{
			return false;
		}

		internal bool DoCloseSpline<K>(K spline) where K : ISpline
		{
			return false;
		}

		public ExtrudeSettings(T shape)
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			m_Shape = default(T);
			m_CapEnds = false;
			m_FlipNormals = false;
			m_SegmentCount = 0;
			m_Radius = 0f;
			m_Range = default(Vector2);
		}

		public ExtrudeSettings(int segments, bool capped, float2 range, float radius, T shape)
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			m_Shape = default(T);
			m_CapEnds = false;
			m_FlipNormals = false;
			m_SegmentCount = 0;
			m_Radius = 0f;
			m_Range = default(Vector2);
		}
	}
}
