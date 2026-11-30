using Core.Updater;
using Framework.Core.Now;
using UI;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerHealthPanelUpdater : IUpdater
	{
		private readonly HealthBarView _healthBarView;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private int _oldHp;

		private readonly float _initSpeed;

		private readonly AnimationState _animState;

		private bool _isCriticalHealth;

		private bool _isKnockout;

		private HealthBarView.HealthState _healthState;

		private bool _isInited;

		public PlayerHealthPanelUpdater(HealthBarView healthBarView, IBattleEntitiesModel battleEntitiesModel, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
