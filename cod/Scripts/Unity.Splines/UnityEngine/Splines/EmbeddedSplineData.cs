using System;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	[Serializable]
	public class EmbeddedSplineData
	{
		[SerializeField]
		private SplineContainer m_Container;

		[SerializeField]
		private int m_SplineIndex;

		[SerializeField]
		private EmbeddedSplineDataType m_Type;

		[SerializeField]
		private string m_Key;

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

		public int SplineIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public EmbeddedSplineDataType Type
		{
			get
			{
				return EmbeddedSplineDataType.Int;
			}
			set
			{
			}
		}

		public string Key
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public EmbeddedSplineData()
		{
		}

		public EmbeddedSplineData(string key, EmbeddedSplineDataType type, SplineContainer container = null, int splineIndex = 0)
		{
		}

		public bool TryGetSpline(out Spline spline)
		{
			spline = null;
			return false;
		}

		public bool TryGetFloatData(out SplineData<float> data)
		{
			data = null;
			return false;
		}

		public bool TryGetFloat4Data(out SplineData<float4> data)
		{
			data = null;
			return false;
		}

		public bool TryGetIntData(out SplineData<int> data)
		{
			data = null;
			return false;
		}

		public bool TryGetObjectData(out SplineData<Object> data)
		{
			data = null;
			return false;
		}

		public SplineData<float> GetOrCreateFloatData()
		{
			return null;
		}

		public SplineData<float4> GetOrCreateFloat4Data()
		{
			return null;
		}

		public SplineData<int> GetOrCreateIntData()
		{
			return null;
		}

		public SplineData<Object> GetOrCreateObjectData()
		{
			return null;
		}
	}
}
