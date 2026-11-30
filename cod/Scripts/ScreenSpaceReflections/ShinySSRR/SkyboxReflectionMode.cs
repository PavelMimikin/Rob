using UnityEngine;

namespace ShinySSRR
{
	public enum SkyboxReflectionMode
	{
		[InspectorName("Disabled")]
		Disabled = 0,
		[InspectorName("Visible Sky Only")]
		VisibleSkyOnly = 1,
		[InspectorName("Automatic Cubemap")]
		Cubemap = 2,
		[InspectorName("User Defined Cubemap")]
		CustomCubemap = 3
	}
}
