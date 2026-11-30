using System;
using Unity.Mathematics;

namespace UnityEngine.Splines.ExtrusionShapes
{
	[Serializable]
	public class SplineShape : IExtrudeShape
	{
		public enum Axis
		{
			X = 0,
			Y = 1,
			Z = 2
		}

		[SerializeField]
		private SplineContainer m_Template;

		[SerializeField]
		[SplineIndex("m_Template")]
		private int m_SplineIndex;

		[SerializeField]
		[Min(2f)]
		private int m_SideCount;

		[SerializeField]
		[Tooltip("The axis of the template spline to be used when winding the vertices along the extruded mesh.")]
		public Axis m_Axis;

		public int SideCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public SplineContainer SplineContainer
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

		public Spline Spline
		{
			get
			{
				return null;
			}
		}

		public float2 GetPosition(float t, int index)
		{
			return default(float2);
		}
	}
}
