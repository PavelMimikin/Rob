using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public class BufferedRTHandleSystem : IDisposable
	{
		private Dictionary<int, RTHandle[]> m_RTHandles;

		private RTHandleSystem m_RTHandleSystem;

		private bool m_DisposedValue;

		public int maxWidth
		{
			get
			{
				return 0;
			}
		}

		public int maxHeight
		{
			get
			{
				return 0;
			}
		}

		public RTHandleProperties rtHandleProperties
		{
			get
			{
				return default(RTHandleProperties);
			}
		}

		public RTHandle GetFrameRT(int bufferId, int frameIndex)
		{
			return null;
		}

		public void ClearBuffers(CommandBuffer cmd)
		{
		}

		public void AllocBuffer(int bufferId, Func<RTHandleSystem, int, RTHandle> allocator, int bufferCount)
		{
		}

		public void AllocBuffer(int bufferId, int bufferCount, ref RenderTextureDescriptor descriptor, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
		}

		public void ReleaseBuffer(int bufferId)
		{
		}

		public void SwapAndSetReferenceSize(int width, int height)
		{
		}

		public void ResetReferenceSize(int width, int height)
		{
		}

		public int GetNumFramesAllocated(int bufferId)
		{
			return 0;
		}

		public Vector2 CalculateRatioAgainstMaxSize(int width, int height)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private void Swap()
		{
		}

		private void Dispose(bool disposing)
		{
		}

		public void Dispose()
		{
		}

		public void ReleaseAll()
		{
		}
	}
}
