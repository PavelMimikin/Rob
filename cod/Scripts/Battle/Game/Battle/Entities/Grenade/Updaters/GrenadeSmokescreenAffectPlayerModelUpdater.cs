using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.Player;
using Models.Models.Grenade;
using Models.References.Grenade;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeSmokescreenAffectPlayerModelUpdater : UpdaterPoolItem, IUpdater
	{
		private const float _secondsToMilliseconds = 1000f;

		private IBattleEntitiesModel _battleEntitiesModel;

		private GrenadeDataInterpolationModel _dataInterpolation;

		private GrenadeDescription _grenadeDescription;

		private GrenadeViewDescriptions _viewDescriptions;

		private GrenadeViewDescription _viewDescription;

		private IMovementModel _grenadePosition;

		private INow _now;

		private float _grenadeRadiusSqr;

		private float _grenadeRadiusOuterSqr;

		private IReadOnlyDictionary<int, BattleCharacterEntityView> _characterViews;

		private bool _isTriggered;

		private long _endTs;

		private long _startTs;

		public GrenadeSmokescreenAffectPlayerModelUpdater Init(GrenadeModel grenade, GrenadeClientModel client, IBattleEntitiesModel battleEntitiesModel, GrenadeViewDescriptions viewDescriptions, INow now, IReadOnlyDictionary<int, BattleCharacterEntityView> characterViews)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private float SmokeLevelByDistance(PlayerEntityModel player)
		{
			return 0f;
		}

		void IUpdater.Update()
		{
		}
	}
}
