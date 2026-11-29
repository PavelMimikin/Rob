using System;
using UnityEngine.Serialization;

namespace UnityEngine.Splines;

[Serializable]
public struct DataPoint<TDataType> : IComparable<DataPoint<TDataType>>, IComparable<float>, IDataPoint
{
	[FormerlySerializedAs("m_Time")]
	[SerializeField]
	private float m_Index = 0f;

	[SerializeField]
	private TDataType m_Value = default;

	public float Index
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public TDataType Value
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public DataPoint(float index, TDataType value)
	{
	}

	public int CompareTo(DataPoint<TDataType> other)
	{
		return 0;
	}

	public int CompareTo(float other)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
