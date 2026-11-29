using System;
using Models.Physics.Manifolds.Data;
using Models.Physics.Manifolds.Data.Output;
using Models.Physics.NarrowPhase.Utils;
using Models.Physics.Utils;

namespace Models.Physics.Manifolds.Types;

public static class PhysicsManifoldDelegates
{
	public delegate int ManifoldTestDelegate<T>(in T input, in ManifoldSettings settings, NarrowPhaseContactCache[] contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in ManifoldTestOutputPointer outputPointer, in ManifoldPoint[] outputMemory) where T : struct;

	public delegate void ManifoldBatchTestDelegate<T>(in Span<T> inputs, in ManifoldSettings settings, in Span<NarrowPhaseContactCache> contactCachesPrev, NarrowPhaseContactCache[] contactCaches, in Span<ManifoldTestOutputPointer> outputPointers, in ManifoldPoint[] outputMemory) where T : struct;
}
