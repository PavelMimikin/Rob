using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	public class ConstantBuffer
	{
		private static List<ConstantBufferBase> m_RegisteredConstantBuffers;

		public static void PushGlobal<CBType>(CommandBuffer cmd, [In][IsReadOnly] ref CBType data, int shaderId) where CBType : struct
		{
		}

		public static void PushGlobal<CBType>(BaseCommandBuffer cmd, [In][IsReadOnly] ref CBType data, int shaderId) where CBType : struct
		{
		}

		public static void PushGlobal<CBType>([In][IsReadOnly] ref CBType data, int shaderId) where CBType : struct
		{
		}

		public static void Push<CBType>(CommandBuffer cmd, [In][IsReadOnly] ref CBType data, ComputeShader cs, int shaderId) where CBType : struct
		{
		}

		public static void Push<CBType>(IComputeCommandBuffer cmd, [In][IsReadOnly] ref CBType data, ComputeShader cs, int shaderId) where CBType : struct
		{
		}

		public static void Push<CBType>([In][IsReadOnly] ref CBType data, ComputeShader cs, int shaderId) where CBType : struct
		{
		}

		public static void Push<CBType>(CommandBuffer cmd, [In][IsReadOnly] ref CBType data, Material mat, int shaderId) where CBType : struct
		{
		}

		public static void Push<CBType>(BaseCommandBuffer cmd, [In][IsReadOnly] ref CBType data, Material mat, int shaderId) where CBType : struct
		{
		}

		public static void Push<CBType>([In][IsReadOnly] ref CBType data, Material mat, int shaderId) where CBType : struct
		{
		}

		public static void UpdateData<CBType>(CommandBuffer cmd, [In][IsReadOnly] ref CBType data) where CBType : struct
		{
		}

		public static void UpdateData<CBType>(BaseCommandBuffer cmd, [In][IsReadOnly] ref CBType data) where CBType : struct
		{
		}

		public static void UpdateData<CBType>([In][IsReadOnly] ref CBType data) where CBType : struct
		{
		}

		public static void SetGlobal<CBType>(CommandBuffer cmd, int shaderId) where CBType : struct
		{
		}

		public static void SetGlobal<CBType>(BaseCommandBuffer cmd, int shaderId) where CBType : struct
		{
		}

		public static void SetGlobal<CBType>(int shaderId) where CBType : struct
		{
		}

		public static void Set<CBType>(CommandBuffer cmd, ComputeShader cs, int shaderId) where CBType : struct
		{
		}

		public static void Set<CBType>(IComputeCommandBuffer cmd, ComputeShader cs, int shaderId) where CBType : struct
		{
		}

		public static void Set<CBType>(ComputeShader cs, int shaderId) where CBType : struct
		{
		}

		public static void Set<CBType>(Material mat, int shaderId) where CBType : struct
		{
		}

		public static void ReleaseAll()
		{
		}

		internal static void Register(ConstantBufferBase cb)
		{
		}
	}
	public class ConstantBuffer<CBType> : ConstantBufferBase where CBType : struct
	{
		private HashSet<int> m_GlobalBindings;

		private CBType[] m_Data;

		private ComputeBuffer m_GPUConstantBuffer;

		public void UpdateData(CommandBuffer cmd, [In][IsReadOnly] ref CBType data)
		{
		}

		public void UpdateData(BaseCommandBuffer cmd, [In][IsReadOnly] ref CBType data)
		{
		}

		public void UpdateData([In][IsReadOnly] ref CBType data)
		{
		}

		public void SetGlobal(CommandBuffer cmd, int shaderId)
		{
		}

		public void SetGlobal(BaseCommandBuffer cmd, int shaderId)
		{
		}

		public void SetGlobal(int shaderId)
		{
		}

		public void Set(CommandBuffer cmd, ComputeShader cs, int shaderId)
		{
		}

		public void Set(IComputeCommandBuffer cmd, ComputeShader cs, int shaderId)
		{
		}

		public void Set(ComputeShader cs, int shaderId)
		{
		}

		public void Set(Material mat, int shaderId)
		{
		}

		public void Set(MaterialPropertyBlock mpb, int shaderId)
		{
		}

		public void PushGlobal(CommandBuffer cmd, [In][IsReadOnly] ref CBType data, int shaderId)
		{
		}

		public void PushGlobal(BaseCommandBuffer cmd, [In][IsReadOnly] ref CBType data, int shaderId)
		{
		}

		public void PushGlobal([In][IsReadOnly] ref CBType data, int shaderId)
		{
		}

		public override void Release()
		{
		}
	}
}
