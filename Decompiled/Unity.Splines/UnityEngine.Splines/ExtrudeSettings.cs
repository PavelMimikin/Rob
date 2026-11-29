using Unity.Mathematics;

namespace UnityEngine.Splines;

public struct ExtrudeSettings<T> where T : IExtrudeShape
{
	private const int k_SegmentsMin = 2;

	private const int k_SegmentsMax = 4096;

	private const float k_RadiusMin = 1E-05f;

	private const float k_RadiusMax = 10000f;

	[SerializeField]
	private T m_Shape = default;

	[SerializeField]
	private bool m_CapEnds = false;

	[SerializeField]
	private bool m_FlipNormals = false;

	[SerializeField]
	private int m_SegmentCount = 0;

	[SerializeField]
	private float m_Radius = 0f;

	[SerializeField]
	private Vector2 m_Range = default;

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
			return default;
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
			return default;
		}
		set
		{
		}
	}

	internal int sides => 0;

	internal bool wrapped => false;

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
	}

	public ExtrudeSettings(int segments, bool capped, float2 range, float radius, T shape)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
	}
}
