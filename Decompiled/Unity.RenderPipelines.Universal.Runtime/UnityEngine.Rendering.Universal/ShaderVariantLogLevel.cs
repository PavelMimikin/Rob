using System;

namespace UnityEngine.Rendering.Universal;

[Obsolete("This is obsolete, UnityEngine.Rendering.ShaderVariantLogLevel instead. #from(2022.2) #breakingFrom(2023.1)", true)]
public enum ShaderVariantLogLevel
{
	Disabled,
	[InspectorName("Only URP Shaders")]
	OnlyUniversalRPShaders,
	[InspectorName("All Shaders")]
	AllShaders
}
