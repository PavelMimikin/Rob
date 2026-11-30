using System.Collections.Generic;
using Content.Disposable;
using Game.Battle.Cars;
using UnityEngine;

namespace Game.Battle
{
	public class ExhaustSmokeVfxSpawner : MonoBehaviour
	{
		private readonly HashSet<IDisposableContent<ExhaustSmokeVfx>> _current;

		public void PlayVfx(IDisposableContent<ExhaustSmokeVfx> vfx)
		{
		}

		public void StopVfx(IDisposableContent<ExhaustSmokeVfx> vfx)
		{
		}

		public void Clear()
		{
		}

		private void DisposeVfx(IDisposableContent<ExhaustSmokeVfx> vfxContent)
		{
		}
	}
}
