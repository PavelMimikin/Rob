namespace Game.Targets
{
	public abstract class TargetSubsystemFilter : ITargetSubsystem
	{
		public ITargetObject TargetObject { get; private set; }

		public ITargetProvider TargetProvider { get; private set; }

		public float Distance { get; private set; }

		public abstract void Add(ITargetObject targetObject, ITargetProvider targetProvider, string debugId);

		public abstract void Remove(ITargetObject targetObject, ITargetProvider targetProvider);

		protected abstract bool TryFindTarget(out ITargetObject targetObject, out ITargetProvider targetProvider, out float distance);

		public void UpdateTarget()
		{
		}

		public void Clear()
		{
		}
	}
}
