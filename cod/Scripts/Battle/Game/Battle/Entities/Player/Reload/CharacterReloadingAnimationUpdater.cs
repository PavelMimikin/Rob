using Core.Updater;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Reloading;

namespace Game.Battle.Entities.Player.Reload
{
	public class CharacterReloadingAnimationUpdater : IUpdater
	{
		private readonly CharacterReloadingModel _reloadingModel;

		private readonly CharacterAnimationView _animationView;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly AnimationStateAssistant _animationStateAssistant;

		private bool _isReloading;

		private bool _wasReloading;

		private float _startTime;

		private int _startCastIndex;

		private int _castIndex;

		public CharacterReloadingAnimationUpdater(CharacterReloadingModel reloadingModel, CharacterAnimationView animationView, SelectedWeaponModel selectedWeaponModel)
		{
		}

		public void Update()
		{
		}

		private void DelayReloadingUntilOverrideLayerFinishItsWork(ref bool isReloading, ref float progress, ref int castIndex)
		{
		}
	}
}
