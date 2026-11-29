using System;
using System.Runtime.CompilerServices;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Data.Output;

public struct ManifoldTestOutputPointer
{
	public int StartPointer;

	public int Size;

	public int Count;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly Span<ManifoldPoint> GetSpanByCapacity(in ManifoldPoint[] memory)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly Span<NarrowPhaseContactPointInfo> GetSpanByCapacity(in NarrowPhaseContactPointInfo[] memory)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly Span<ManifoldPoint> GetSpan(in ManifoldPoint[] memory)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly Span<NarrowPhaseContactPointInfo> GetSpan(in NarrowPhaseContactPointInfo[] memory)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
