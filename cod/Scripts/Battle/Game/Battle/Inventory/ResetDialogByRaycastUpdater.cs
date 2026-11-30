using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Shared.Models.Screens;
using Models.Models.BattleCharacter;
using Models.Models.InteractRaycast;
using Models.Models.WorldEntities;

namespace Game.Battle.Inventory
{
	public class ResetDialogByRaycastUpdater : UpdaterPoolItem, IUpdater
	{
		private BattleCharacterModel _characterModel;

		private IScreenModel _screenModel;

		private InteractRaycastModel _interactRaycastModel;

		private int _entityId;

		private WorldEntitiesModel _worldEntitiesModel;

		private INow _now;

		public ResetDialogByRaycastUpdater Init(BattleCharacterModel characterModel, IScreenModel screenModel, InteractRaycastModel interactRaycastModel, int entityId, WorldEntitiesModel worldEntitiesModel, INow now)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
