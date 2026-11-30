using System;
using System.Collections.Generic;
using Game.Targets;

namespace Game.Battle.Target
{
	public class TargetSubsystemFilters : TargetSubsystemFilter
	{
		private readonly Dictionary<Type, TargetSubsystemFilter> _subsystems;

		private readonly List<ValueTuple<TargetSubsystemFilter, UpdatePolicy>> _filters;

		public TargetSubsystemFilters AddSubsystem<T>(TargetSubsystem<T> subsystem, UpdatePolicy updatePolicy) where T : ITargetObject
		{
			return null;
		}

		public void ClearAll()
		{
		}

		public override void Add(ITargetObject targetObject, ITargetProvider targetProvider, string debugId)
		{
		}

		public override void Remove(ITargetObject targetObject, ITargetProvider targetProvider)
		{
		}

		protected override bool TryFindTarget(out ITargetObject resultTargetObject, out ITargetProvider resultTargetProvider, out float resultDistance)
		{
			resultTargetObject = null;
			resultTargetProvider = null;
			resultDistance = default(float);
			return false;
		}
	}
}
