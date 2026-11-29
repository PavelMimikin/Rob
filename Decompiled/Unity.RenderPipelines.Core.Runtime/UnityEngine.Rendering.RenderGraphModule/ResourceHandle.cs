using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.RenderGraphModule;

internal readonly struct ResourceHandle : IEquatable<ResourceHandle>
{
	private const uint kValidityMask = 4294901760u;

	private const uint kIndexMask = 65535u;

	private readonly uint m_Value = 0u;

	private readonly int m_Version = 0;

	private readonly RenderGraphResourceType m_Type = RenderGraphResourceType.Texture;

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
	}

	internal ResourceHandle(in ResourceHandle h, int version)
	{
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
