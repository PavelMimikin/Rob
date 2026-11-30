using System;
using Unity.Mathematics;

namespace UnityEngine.Splines
{
	[Serializable]
	public struct SplineInfo : IEquatable<SplineInfo>, ISerializationCallbackReceiver
	{
		[SerializeField]
		private Object m_Object;

		[SerializeReference]
		private ISplineContainer m_Container;

		[SerializeField]
		private int m_SplineIndex;

		public Object Object
		{
			get
			{
				return null;
			}
		}

		public ISplineContainer Container
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Transform Transform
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

		public int Index
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float4x4 LocalToWorld
		{
			get
			{
				return default(float4x4);
			}
		}

		public SplineInfo(ISplineContainer container, int index)
		{
			m_Object = null;
			m_Container = null;
			m_SplineIndex = 0;
		}

		public bool Equals(SplineInfo other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
