using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Models.Models.HitBoxes;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class BattleAssistanceUpdater : IUpdater
	{
		private readonly IUpdater[] _updaters;

		public BattleAssistanceUpdater(GlobalModel globalModel, BattleModel battleModel, PlayerEntityModel playerModel, RaycastModel raycastModel, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, BattleScreenView battleScreenView, BattleAssistanceViewDescription battleAssistanceViewDescription)
		{
		}

		public void Update()
		{
		}
	}
}
