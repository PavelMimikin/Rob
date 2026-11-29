using System;

namespace UnityEngine.Rendering;

internal struct RenderersParameters
{
	[Flags]
	public enum Flags
	{
		None = 0,
		UseBoundingSphereParameter = 1
	}

	public static class ParamNames
	{
		public static readonly int _BaseColor;

		public static readonly int unity_SpecCube0_HDR;

		public static readonly int unity_SHCoefficients;

		public static readonly int unity_LightmapST;

		public static readonly int unity_ObjectToWorld;

		public static readonly int unity_WorldToObject;

		public static readonly int unity_MatrixPreviousM;

		public static readonly int unity_MatrixPreviousMI;

		public static readonly int unity_WorldBoundingSphere;

		public static readonly int unity_RendererUserValuesPropertyEntry;

		public static readonly int[] DOTS_ST_WindParams;

		public static readonly int[] DOTS_ST_WindHistoryParams;

		static ParamNames()
		{
		}
	}

	public struct ParamInfo
	{
		public int index;

		public int gpuAddress;

		public int uintOffset;

		public bool valid => false;
	}

	private static int s_uintSize;

	public ParamInfo lightmapScale = default;

	public ParamInfo localToWorld = default;

	public ParamInfo worldToLocal = default;

	public ParamInfo matrixPreviousM = default;

	public ParamInfo matrixPreviousMI = default;

	public ParamInfo shCoefficients = default;

	public ParamInfo rendererUserValues = default;

	public ParamInfo boundingSphere = default;

	public ParamInfo[] windParams = null;

	public ParamInfo[] windHistoryParams = null;

	public static GPUInstanceDataBuffer CreateInstanceDataBuffer(Flags flags, in InstanceNumInfo instanceNumInfo)
	{
		return null;
	}

	public RenderersParameters(in GPUInstanceDataBuffer instanceDataBuffer)
	{
	}
}
