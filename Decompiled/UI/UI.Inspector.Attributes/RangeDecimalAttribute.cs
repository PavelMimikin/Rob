using UnityEngine;

namespace UI.Inspector.Attributes;

public class RangeDecimalAttribute : PropertyAttribute
{
	public float Min { get; }

	public float Max { get; }

	public int Decimals { get; }

	public RangeDecimalAttribute(float min, float max, int decimals = 1)
	{
	}
}
