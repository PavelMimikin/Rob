using System;

namespace UnityEngine.Splines;

public struct SplineComputeBufferScope<T>(T spline) : IDisposable where T : ISpline
{
	private T m_Spline = default;

	private int m_KnotCount = 0;

	private ComputeBuffer m_CurveBuffer = null;

	private ComputeBuffer m_LengthBuffer = null;

	private ComputeShader m_Shader = null;

	private string m_Info = null;

	private string m_Curves = null;

	private string m_CurveLengths = null;

	private int m_Kernel = 0;

	public Vector4 Info
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public ComputeBuffer Curves => null;

	public ComputeBuffer CurveLengths => null;

	public void Bind(ComputeShader shader, int kernel, string info, string curves, string lengths)
	{
	}

	public void Dispose()
	{
	}

	public void Upload()
	{
	}
}
