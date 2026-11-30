using Core.Updater;
using Framework.Core.Now;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterStateModel;
using Models.Models.BecomeRobber;
using Models.Models.CustomizationModel;
using Models.Models.InVehicle;
using Models.Models.PrimitiveModel;
using Models.References.Battle;

namespace Game.Battle.Entities.BattleCharacter.Customize.Updaters
{
	public class CharacterBagAndMaskVisibleModelUpdater : IUpdater
	{
		private const int _maskVisibleEndTs = 1450;

		private readonly CharacterCustomizationModel _characterCustomizationModel;

		private readonly IPrimitiveModel<PlayerRoleDescription> _role;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly BecomeRobberModel _becomeRobberModel;

		private readonly InVehicleModel _inVehicleModel;

		private readonly CharacterPoliceBodiesViewDescription _characterCopBodiesViewDescription;

		private readonly ICustomizationModel _customizationModel;

		private readonly INow _now;

		private BattleCharacterState _state;

		public CharacterBagAndMaskVisibleModelUpdater(BattleCharacterModel battleCharacterModel, CharacterCustomizationModel characterCustomizationModel, INow now, CharacterPoliceBodiesViewDescription characterCopBodiesViewDescription, ICustomizationModel customizationModel)
		{
		}

		public void Update()
		{
		}
	}
}
