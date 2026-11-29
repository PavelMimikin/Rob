using System;
using Unity.Mathematics;

namespace UnityEngine.Splines;

[Serializable]
public struct SplineInfo : IEquatable<SplineInfo>, ISerializationCallbackReceiver
{
	[SerializeField]
	private Object m_Object = null;

	[SerializeReference]
	private ISplineContainer m_Container = null;

	[SerializeField]
	private int m_SplineIndex = 0;

	public Object Object => null;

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

	public Transform Transform => null;

	public Spline Spline => null;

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

	public float4x4 LocalToWorld => default;

	public SplineInfo(ISplineContainer container, int index)
	{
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
