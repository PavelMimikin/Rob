using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule
{
	[IsReadOnly]
	internal struct ResourceHandle : IEquatable<ResourceHandle>
	{
		private const uint kValidityMask = 4294901760u;

		private const uint kIndexMask = 65535u;

		private readonly uint m_Value;

		private readonly int m_Version;

		private readonly RenderGraphResourceType m_Type;

		private static uint s_CurrentValidBit;

		private static uint s_SharedResourceValidBit;

		public int index
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public int iType
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public int version
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return 0;
			}
		}

		public RenderGraphResourceType type
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return RenderGraphResourceType.Texture;
			}
		}

		public bool IsVersioned
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return false;
			}
		}

		internal ResourceHandle(int value, RenderGraphResourceType type, bool shared)
		{
			m_Value = 0u;
			m_Version = 0;
			m_Type = RenderGraphResourceType.Texture;
		}

		internal ResourceHandle([In][IsReadOnly] ref ResourceHandle h, int version)
		{
			m_Value = 0u;
			m_Version = 0;
			m_Type = RenderGraphResourceType.Texture;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool IsValid()
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool IsNull()
		{
			return false;
		}

		public static void NewFrame(int executionIndex)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(ResourceHandle hdl)
		{
			return false;
		}

		public static bool operator ==(ResourceHandle lhs, ResourceHandle rhs)
		{
			return false;
		}

		public static bool operator !=(ResourceHandle lhs, ResourceHandle rhs)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
