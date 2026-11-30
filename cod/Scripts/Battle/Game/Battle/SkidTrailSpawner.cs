using System.Collections.Generic;
using Content.Disposable;
using Game.Battle.Cars;
using UnityEngine;

namespace Game.Battle
{
	public class SkidTrailSpawner : MonoBehaviour
	{
		private readonly HashSet<IDisposableContent<SkidTrail>> _trails;

		private readonly Queue<IDisposableContent<SkidTrail>> _toDestroy;

		public void StartTrail(IDisposableContent<SkidTrail> trail)
		{
		}

		public void EndTrailAndStartDestroyTimer(IDisposableContent<SkidTrail> trail, float time)
		{
		}

		private void StartDestroyTimer(float time)
		{
		}

		private void DestroyTrail()
		{
		}

		public void Clear()
		{
		}

		private void DisposeTrail(IDisposableContent<SkidTrail> trailContent)
		{
		}
	}
}
