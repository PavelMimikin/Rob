using Core;
using Framework.Core.Now;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Models.Models.BattleCharacter;

namespace Game.Battle.Markers.Scream
{
	public class CharacterCopScreamViewUpdater : LODUpdater
	{
		private readonly MarkersModel _markersModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly BattleCharacterModel _characterServerModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly BattleCharacterEntityView _characterView;

		private readonly CopSurrenderViewDescription _surrenderViewDescription;

		private readonly ScreamMarkerModel _screamMarkerModel;

		private readonly DefaultMarkerModel _attentionMarkerModel;

		private bool _isActive;

		public CharacterCopScreamViewUpdater(BattleModel battleModel, BattleCharacterModel characterServerModel, IBattleEntitiesModel battleEntitiesModel, INow now, BattleCharacterEntityView characterView, BattleScreenContent screenContent, IRegisterDisposable registerDisposable)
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
	}
}
