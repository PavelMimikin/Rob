using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.EntityModel.Player;
using Game.Battle.Equipment.Weapon;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerRendersVisibleViewUpdater : IUpdater
	{
		private readonly PlayerEntityModel _playerEntityModel;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly RendersVisibleView _rendersVisibleView;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private CharacterWeaponView _characterWeaponView;

		private RendersVisibleView.Mode? _renderVisibleMode;

		public PlayerRendersVisibleViewUpdater(PlayerEntityModel playerEntityModel, SelectedWeaponModel selectedWeaponModel, RendersVisibleView rendersVisibleView, WeaponViewDescriptions weaponViewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
