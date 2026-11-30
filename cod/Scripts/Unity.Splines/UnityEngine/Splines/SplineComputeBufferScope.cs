using System;

namespace UnityEngine.Splines
{
	public struct SplineComputeBufferScope<T> : IDisposable where T : ISpline
	{
		private T m_Spline;

		private int m_KnotCount;

		private ComputeBuffer m_CurveBuffer;

		private ComputeBuffer m_LengthBuffer;

		private ComputeShader m_Shader;

		private string m_Info;

		private string m_Curves;

		private string m_CurveLengths;

		private int m_Kernel;

		public Vector4 Info
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector4);
			}
		}

		public ComputeBuffer Curves
		{
			get
			{
				return null;
			}
		}

		public ComputeBuffer CurveLengths
		{
			get
			{
				return null;
			}
		}

		public SplineComputeBufferScope(T spline)
		{
			m_Spline = default(T);
			m_KnotCount = 0;
			m_CurveBuffer = null;
			m_LengthBuffer = null;
			m_Shader = null;
			m_Info = null;
			m_Curves = null;
			m_CurveLengths = null;
			m_Kernel = 0;
		}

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
}
