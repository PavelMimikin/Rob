using Models.Models.BattleCharacter;
using Utils.UiState;

namespace Game.Battle.Entities.BattleCharacter.Updaters
{
	public class CharacterBodyPoseStateUpdater : LODUpdater
	{
		private readonly BattleCharacterModel _model;

		private readonly EnumStateElement<BodyPose> _stateGroup;

		private BodyPose _pose;

		public CharacterBodyPoseStateUpdater(BattleCharacterModel model, EnumStateElement<BodyPose> stateGroup)
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStop()
		{
		}

		private BodyPose GetBodyPose()
		{
			return BodyPose.Stand;
		}
	}
}
