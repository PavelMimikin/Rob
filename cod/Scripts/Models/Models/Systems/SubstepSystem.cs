using System.Collections.Generic;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Utils.Systems;

namespace Models.Systems
{
	public class SubstepSystem : IUpdateSystem
	{
		private readonly int _substepsCount;

		private readonly SetTick _substepTick;

		private readonly List<IUpdateSystem> _systems;

		public SubstepSystem(int substepsCount, long parentTickPeriod)
		{
		}

		public T AddSystem<T>(T system) where T : IUpdateSystem
		{
			return default(T);
		}

		public void Update(ITick tick)
		{
		}

		private static void SetSubstepTickData(ITick tick, SetTick substepTick, int substepsCount, int substepIndex)
		{
		}
	}
}
