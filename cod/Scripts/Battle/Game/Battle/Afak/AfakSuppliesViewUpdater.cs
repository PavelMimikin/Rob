using Core;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter.Equipment;
using Game.Battle.Equipment.UsableItem;

namespace Game.Battle.Afak
{
	public class AfakSuppliesViewUpdater : IUpdater
	{
		private enum State
		{
			None = 0,
			Syringe = 1,
			Stapler = 2,
			Bandage = 3
		}

		private readonly CharacterUseItemModel _useItemModel;

		private readonly AfakSuppliesView _afakSuppliesView;

		private readonly UsableItemViewDescriptions _usableItemViewDescriptions;

		private State _state;

		public AfakSuppliesViewUpdater(CharacterUseItemModel useItemModel, AfakSuppliesView afakSuppliesView, UsableItemViewDescriptions usableItemViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
