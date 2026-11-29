using Unity.Mathematics;

namespace UnityEngine.Splines;

public abstract class SplineComponent : MonoBehaviour
{
	public enum AlignAxis
	{
		[InspectorName("Object X+")]
		XAxis,
		[InspectorName("Object Y+")]
		YAxis,
		[InspectorName("Object Z+")]
		ZAxis,
		[InspectorName("Object X-")]
		NegativeXAxis,
		[InspectorName("Object Y-")]
		NegativeYAxis,
		[InspectorName("Object Z-")]
		NegativeZAxis
	}

	private readonly float3[] m_AlignAxisToVector;

	protected float3 GetAxis(AlignAxis axis)
	{
		return default;
	}
}
