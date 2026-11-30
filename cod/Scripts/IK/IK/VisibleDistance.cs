using UnityEngine;

namespace IK
{
	public enum VisibleDistance
	{
		None = int.MaxValue,
		Close = 0,
		Medium = 1,
		Far = 2,
		[InspectorName(null)]
		Cull = 3
	}
}
