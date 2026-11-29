using UnityEngine;

namespace ShinySSRR;

public enum SkyboxReflectionMode
{
	[InspectorName("Disabled")]
	Disabled,
	[InspectorName("Visible Sky Only")]
	VisibleSkyOnly,
	[InspectorName("Automatic Cubemap")]
	Cubemap,
	[InspectorName("User Defined Cubemap")]
	CustomCubemap
}
