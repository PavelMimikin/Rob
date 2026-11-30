namespace Game.Targets
{
	public interface ITargetSubsystem
	{
		void Add(ITargetObject targetObject, ITargetProvider targetProvider, string debugId);

		void Remove(ITargetObject targetObject, ITargetProvider targetProvider);
	}
}
