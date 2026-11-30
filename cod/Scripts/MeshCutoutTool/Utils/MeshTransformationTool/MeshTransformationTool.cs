using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Unity.Jobs;
using UnityEngine;
using Utils.MeshTransformationTool.Simplify;

namespace Utils.MeshTransformationTool
{
	public class MeshTransformationTool
	{
		private const int _capacity = 32;

		private const int _invalidIndex = -1;

		private readonly Queue<ValueTuple<int, JobType>> _sequentialJobsQueue;

		private readonly DelayedCutoutJobContainer[] _cutoutJobContainers;

		private readonly DelayedSimplifyJobContainer[] _simplifyJobContainers;

		private readonly CutoutHandler _cutoutHandler;

		private readonly SimplifyHandler _simplifyHandler;

		private JobHandle? _currentSequentialJobHandle;

		private int _freeJobIndex;

		public Task<MeshResult> Cutout(Mesh originalMesh, Obb[] obb, ExecutionOptions options, CancellationToken token)
		{
			return null;
		}

		private Task<MeshResult> EnqueueSequentialCutout(Mesh originalMesh, Obb[] obb, CancellationToken cancellationToken)
		{
			return null;
		}

		public Mesh CutoutImmediately(Mesh originalMesh, Obb[] obb)
		{
			return null;
		}

		public void Update()
		{
		}

		private void IncrementFreeJobIndex(ref int freeJobIndex)
		{
		}

		private void CheckThatAnyJobWasFreedIfQueueIsFull(ref int freeJobIndex)
		{
		}

		public Task<MeshResult> Simplify(Mesh originalMesh, float quality, ExecutionOptions options, CancellationToken token)
		{
			return null;
		}

		public Mesh SimplifyImmediately(Mesh originalMesh)
		{
			return null;
		}

		private Task<MeshResult> EnqueueSequentialSimplification(Mesh originalMesh, float quality, CancellationToken cancellationToken)
		{
			return null;
		}

		public void Clear()
		{
		}
	}
}
