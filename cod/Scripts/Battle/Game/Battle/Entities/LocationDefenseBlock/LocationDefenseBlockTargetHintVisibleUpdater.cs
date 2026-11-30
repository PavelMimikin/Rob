using Core;
using Core.Updater;
using Game.Battle.Entities.DefenseBlock;
using Game.Battle.TargetHint;
using Game.Targets;
using Models.Models.DefenseBlock;

namespace Game.Battle.Entities.LocationDefenseBlock
{
	public class LocationDefenseBlockTargetHintVisibleUpdater : IUpdater
	{
		private readonly ITargetObject _targetObject;

		private readonly DefenseBlockPublicModel _defenseBlock;

		private readonly DefenseBlockModel _defenseBlockModel;

		private readonly TargetHintObjectsModel _targetHintObjectsModel;

		private bool _shouldBeAdded;

		public LocationDefenseBlockTargetHintVisibleUpdater(BattleModel battleModel, ITargetObject targetObject, DefenseBlockPublicModel defenseBlock, DefenseBlockModel defenseBlockModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
