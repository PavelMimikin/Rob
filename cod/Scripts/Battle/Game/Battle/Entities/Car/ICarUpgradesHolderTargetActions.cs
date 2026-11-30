using Game.Battle.Target;

namespace Game.Battle.Entities.Car
{
	public interface ICarUpgradesHolderTargetActions
	{
		TargetAction Open { get; }

		bool HasAccess();
	}
}
