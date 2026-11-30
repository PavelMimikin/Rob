using Models.Models.BattleCharacterStateModel;

namespace Models.Models.RigidBodyEnabledModel
{
	public class BattleCharacterRigidBodyEnabledModel : IRigidBodyEnabledModel
	{
		private readonly IBattleCharacterStateModel _stateModel;

		public bool Value
		{
			get
			{
				return false;
			}
		}

		public BattleCharacterRigidBodyEnabledModel(IBattleCharacterStateModel stateModel)
		{
		}
	}
}
