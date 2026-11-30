using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Global.SkinCenter.Customization.Views;
using Models.Models.BattleCharacter;
using Models.Models.CharacterControllerGround;
using Models.Models.CharacterSpeed;
using Models.Models.PrimitiveModel;
using Models.References.Character;
using Models.References.DirtyingSettings;

namespace Game.Battle.Entities.BattleCharacter.Dirtying
{
	public class CharacterDirtyingLevelViewUpdater : LODUpdater
	{
		private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState;

		private readonly CharacterControllerGroundModel _characterControllerGroundModel;

		private readonly CharacterCustomizationView _customizationView;

		private readonly CharacterRelativeVelocityModel _relativeVelocity;

		private readonly CharacterSpeedModel _speedModel;

		private readonly DirtyingLevelSettings _dirtyingLevelSettings;

		private float _currentLevel;

		public CharacterDirtyingLevelViewUpdater(CharacterCustomizationView customizationView, BattleCharacterModel characterModel, CharacterClientModel client, DirtyingLevelSettings dirtyingLevelSettings)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}
	}
}
