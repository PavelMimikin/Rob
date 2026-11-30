using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Data.Output
{
	public struct ManifoldTestOutputPointer
	{
		public int StartPointer;

		public int Size;

		public int Count;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public Span<ManifoldPoint> GetSpanByCapacity([In][IsReadOnly] ref ManifoldPoint[] memory)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<ManifoldPoint>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public Span<NarrowPhaseContactPointInfo> GetSpanByCapacity([In][IsReadOnly] ref NarrowPhaseContactPointInfo[] memory)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<NarrowPhaseContactPointInfo>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public Span<ManifoldPoint> GetSpan([In][IsReadOnly] ref ManifoldPoint[] memory)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<ManifoldPoint>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public Span<NarrowPhaseContactPointInfo> GetSpan([In][IsReadOnly] ref NarrowPhaseContactPointInfo[] memory)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<NarrowPhaseContactPointInfo>);
		}
	}
}
