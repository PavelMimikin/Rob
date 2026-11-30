using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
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

		public Vector4 _DepthSizeInOccluderPixels;

		public Vector4 _OccluderDepthPyramidSize;

		public uint _OccluderMipLayoutSizeX;

		public uint _OccluderMipLayoutSizeY;

		public uint _OcclusionTestDebugFlags;

		public uint _OcclusionCullingCommonPad0;

		public int _OcclusionTestCount;

		public int _OccluderSubviewIndices;

		public int _CullingSplitIndices;

		public int _CullingSplitMask;

		internal OcclusionCullingCommonShaderVariables([In][IsReadOnly] ref OccluderContext occluderCtx, [In][IsReadOnly] ref InstanceOcclusionTestSubviewSettings subviewSettings, bool occlusionOverlayCountVisible, bool overrideOcclusionTestToAlwaysPass)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			_DepthSizeInOccluderPixels = default(Vector4);
			_OccluderDepthPyramidSize = default(Vector4);
			_OccluderMipLayoutSizeX = 0u;
			_OccluderMipLayoutSizeY = 0u;
			_OcclusionTestDebugFlags = 0u;
			_OcclusionCullingCommonPad0 = 0u;
			_OcclusionTestCount = 0;
			_OccluderSubviewIndices = 0;
			_CullingSplitIndices = 0;
			_CullingSplitMask = 0;
		}
	}
}
