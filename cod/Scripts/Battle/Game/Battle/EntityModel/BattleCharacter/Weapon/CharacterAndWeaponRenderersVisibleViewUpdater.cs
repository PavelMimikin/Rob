using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Weapon.Models;
using Models.Models.BattleCharacterStateModel;

namespace Game.Battle.EntityModel.BattleCharacter.Weapon
{
	public class CharacterAndWeaponRenderersVisibleViewUpdater : IUpdater
	{
		private readonly CharacterClientModel _clientModel;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly SelectedWeaponModel _selectedWeaponModel;

		private readonly RendersVisibleView _rendersVisibleView;

		private CharacterWeaponView _characterWeaponView;

		private RendersVisibleView.Mode _renderVisibleMode;

		public CharacterAndWeaponRenderersVisibleViewUpdater(CharacterClientModel clientModel, IBattleCharacterStateModel stateModel, SelectedWeaponModel selectedWeaponModel, RendersVisibleView rendersVisibleView)
		{
		}

		public void Update()
		{
		}
	}
}
