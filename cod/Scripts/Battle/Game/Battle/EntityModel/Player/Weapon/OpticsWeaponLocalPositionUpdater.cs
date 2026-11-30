using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Weapon
{
	public class OpticsWeaponLocalPositionUpdater : IUpdater
	{
		private readonly CharacterWeaponView _view;

		private readonly Transform _transform;

		public OpticsWeaponLocalPositionUpdater(CharacterWeaponView view)
		{
		}

		public void Update()
		{
		}
	}
}
