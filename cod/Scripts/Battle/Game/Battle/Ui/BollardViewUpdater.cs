using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Player.Bollard;
using Models.Data.Role;
using UnityEngine.InputSystem;

namespace Game.Battle.Ui
{
	public class BollardViewUpdater : IUpdater
	{
		private readonly CopsRoleData _copsRoleData;

		private readonly BollardButtonView _bollardView;

		private readonly BollardActiveModel _bollardActiveModel;

		private readonly INow _now;

		private readonly InputAction _activeBollardAction;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		public BollardViewUpdater(BollardButtonView bollardView, BollardActiveModel bollardActiveModel, INow now, InputAction activeBollardAction)
		{
		}

		public void Update()
		{
		}
	}
}
