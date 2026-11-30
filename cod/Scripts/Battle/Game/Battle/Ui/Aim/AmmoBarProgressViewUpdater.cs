using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Equipment.Weapon;
using Models.Models.BattleCharacter;
using Models.Models.SelectedQuickSlot;

namespace Game.Battle.Ui.Aim
{
	public class AmmoBarProgressViewUpdater : IUpdater
	{
		private readonly SelectedQuickSlotModel _selectedQuickSlot;

		private readonly PlayerClientModel _clientModel;

		private readonly AmmoBarView _view;

		public AmmoBarProgressViewUpdater(BattleCharacterModel serverModel, PlayerClientModel clientModel, AmmoBarView view, WeaponViewDescriptions weaponViewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
