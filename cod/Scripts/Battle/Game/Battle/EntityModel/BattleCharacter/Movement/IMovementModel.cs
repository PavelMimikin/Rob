using Models.Models.PositionModel;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public interface IMovementModel : IPositionModel
	{
		float Vx { get; }

		float Vz { get; }
	}
}
