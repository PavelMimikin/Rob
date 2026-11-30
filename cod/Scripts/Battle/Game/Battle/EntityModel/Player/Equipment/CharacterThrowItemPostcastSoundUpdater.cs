using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Equipment.ThrowableItem;
using Models.Models.ItemActionProcess;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Equipment
{
	public class CharacterThrowItemPostcastSoundUpdater : LODUpdater
	{
		private readonly GameObject _soundEmitter;

		private readonly ItemActionProcessModel _itemActionProcessModel;

		private readonly ThrowableItemViewDescriptions _throwableItemViewDescriptions;

		private readonly SelectedItemModel _selectedItem;

		private bool _wasPostcast;

		private ThrowableItemDescription _lastThrowableItem;

		public CharacterThrowItemPostcastSoundUpdater(GameObject soundEmitter, ItemActionProcessModel itemActionProcessModel, ThrowableItemViewDescriptions throwableItemViewDescriptions, SelectedItemModel selectedItem)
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
	}
}
