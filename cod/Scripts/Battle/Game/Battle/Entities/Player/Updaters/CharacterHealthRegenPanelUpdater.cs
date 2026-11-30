using ClientCore.Time;
using Core.Updater;
using Models.Models.TimeEffect;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.Player.Updaters
{
	public class CharacterHealthRegenPanelUpdater : IUpdater
	{
		private const float _tolerance = 0.001f;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly TimeModel _time;

		private readonly HealthBarView _healthBarView;

		private readonly float _initSpeed;

		private readonly AnimationState _animState;

		private bool _isKnockout;

		private TimeEffectModel _healEffectModel;

		private float _wasRatio;

		public CharacterHealthRegenPanelUpdater(IBattleEntitiesModel battleEntitiesModel, TimeModel time, HealthBarView healthBarView)
		{
		}

		public void Update()
		{
		}
	}
}
