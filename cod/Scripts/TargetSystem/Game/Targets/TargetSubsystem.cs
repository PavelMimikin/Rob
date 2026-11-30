using System.Collections.Generic;

namespace Game.Targets
{
	public abstract class TargetSubsystem<TTargetObject> : TargetSubsystemFilter where TTargetObject : ITargetObject
	{
		private readonly TargetModel[] _targetModels;

		private readonly Dictionary<TTargetObject, ITargetProvider> _providersByObjects;

		protected TargetSubsystem(TargetModel[] targetModels)
		{
		}

		public override void Add(ITargetObject targetObject, ITargetProvider targetProvider, string debugId)
		{
		}

		public override void Remove(ITargetObject targetObject, ITargetProvider targetProvider)
		{
		}

		public void Add(TTargetObject targetObject, ITargetProvider targetProvider, string debugId)
		{
		}

		public void Remove(TTargetObject targetObject, ITargetProvider targetProvider)
		{
		}

		private void RemoveTargetObject(TTargetObject targetObject)
		{
		}

		protected bool TryGet(TTargetObject targetObject, out ITargetProvider targetProvider)
		{
			targetProvider = null;
			return false;
		}

		protected abstract void OnAdd(TTargetObject targetObject);

		protected abstract void OnRemove(TTargetObject targetObject);

		protected abstract void OnAddProvider(ITargetProvider targetProvider, string debugId);

		protected abstract void OnRemoveProvider(ITargetProvider targetProvider);
	}
}
