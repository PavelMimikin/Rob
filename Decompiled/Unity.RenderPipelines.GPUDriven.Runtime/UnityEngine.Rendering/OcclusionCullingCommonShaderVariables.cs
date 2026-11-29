namespace UnityEngine.Rendering;

[GenerateHLSL(PackingRules.Exact, true, false, false, 1, false, false, false, -1, ".\\Library\\PackageCache\\com.unity.render-pipelines.core@43eeb73e554f\\Runtime\\GPUDriven\\OcclusionCullingCommonShaderVariables.cs", needAccessors = false, generateCBuffer = true)]
internal struct OcclusionCullingCommonShaderVariables
{
	[HLSLArray(8, typeof(ShaderGenUInt4))]
	public unsafe fixed uint _OccluderMipBounds[32];

	[HLSLArray(6, typeof(Matrix4x4))]
	public unsafe fixed float _ViewProjMatrix[96];

	[HLSLArray(6, typeof(Vector4))]
	public unsafe fixed float _ViewOriginWorldSpace[24];

	[HLSLArray(6, typeof(Vector4))]
	public unsafe fixed float _FacingDirWorldSpace[24];

	[HLSLArray(6, typeof(Vector4))]
	public unsafe fixed float _RadialDirWorldSpace[24];

	public Vector4 _DepthSizeInOccluderPixels = default;

	public Vector4 _OccluderDepthPyramidSize = default;

	public uint _OccluderMipLayoutSizeX = 0u;

	public uint _OccluderMipLayoutSizeY = 0u;

	public uint _OcclusionTestDebugFlags = 0u;

	public uint _OcclusionCullingCommonPad0 = 0u;

	public int _OcclusionTestCount = 0;

	public int _OccluderSubviewIndices = 0;

	public int _CullingSplitIndices = 0;

	public int _CullingSplitMask = 0;

	internal OcclusionCullingCommonShaderVariables(in OccluderContext occluderCtx, in InstanceOcclusionTestSubviewSettings subviewSettings, bool occlusionOverlayCountVisible, bool overrideOcclusionTestToAlwaysPass)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
