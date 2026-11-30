using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Types
{
	public static class PhysicsManifoldDelegates
	{
		public delegate int ManifoldTestDelegate<T>([In][IsReadOnly] ref T input, [In][IsReadOnly] ref ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref ManifoldTestOutputPointer outputPointer, [In][IsReadOnly] ref ManifoldPoint[] outputMemory) where T : struct;

		public delegate void ManifoldBatchTestDelegate<T>([In][IsReadOnly] ref Span<T> inputs, [In][IsReadOnly] ref ManifoldSettings settings, [In][IsReadOnly] ref Span<NarrowPhaseContactCache> contactCachesPrev, NarrowPhaseContactCache[] contactCaches, [In][IsReadOnly] ref Span<ManifoldTestOutputPointer> outputPointers, [In][IsReadOnly] ref ManifoldPoint[] outputMemory) where T : struct;
	}
}
