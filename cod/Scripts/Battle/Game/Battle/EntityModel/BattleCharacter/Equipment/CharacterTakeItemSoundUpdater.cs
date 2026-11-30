using AK.Wwise;
using Game.Battle.EntityModel.Player.Weapon;
using Models.Models.BattleCharacterStateModel;
using Models.Models.QuickSlotSelectProgress;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Equipment
{
	public class CharacterTakeItemSoundUpdater : LODUpdater
	{
		private readonly SelectedItemModel _selectedItemModel;

		private readonly QuickSlotSelectProgressModel _quickSlotSelectProgress;

		private readonly BattleScreenContent _content;

		private readonly GameObject _soundEmitter;

		private readonly BattleCharacterViewDescription _battleCharacterViewDescription;

		private readonly IBattleCharacterStateModel _stateModel;

		private InventoryItemDescription _oldItem;

		private long _quickSlotSelectProgressEndTs;

		public CharacterTakeItemSoundUpdater(SelectedItemModel selectedItemModel, QuickSlotSelectProgressModel quickSlotSelectProgress, BattleScreenContent content, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription, IBattleCharacterStateModel stateModel)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private void PlaySound(Event sound, InventoryItemDescription item)
		{
		}
	}
}
