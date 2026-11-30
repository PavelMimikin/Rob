using Models.Models.PositionModel;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	public class SetMovementModel : IMovementModel, IPositionModel
	{
		public bool IsExtrapolate;

		public bool IsDefault
		{
			get
			{
				return false;
			}
		}

		public float X { get; private set; }

		public float Y { get; private set; }

		public float Z { get; private set; }

		public float Vx { get; private set; }

		public float Vz { get; private set; }

		public long Ts { get; private set; }

		public void Set(MovementData data)
		{
		}
	}
}
