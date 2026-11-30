using AK.Wwise;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Equipment.UsableItem;
using Models.Models.BattleCharacter;
using Models.References.Inventory;
using Utils.LightProbesManager;

namespace Game.Battle.Entities.BattleCharacter.Equipment
{
	public class CharacterSelectedUseItemViewUpdater : LODUpdater
	{
		private readonly UsableItemViewDescriptions _usableItemViewDescriptions;

		private readonly BattleCharacterModel _serverModel;

		private readonly BattleCharacterEntityView _entityView;

		private readonly CharacterClientModel _clientModel;

		private readonly Event _soundEvent;

		private readonly CompositeSharedMaterialsProvider _materialsProvider;

		private readonly SelectedItemModel _selectedItem;

		private IUpdater _updater;

		private UsableItemDescription _oldItem;

		private IRegisterDisposable _disposable;

		public CharacterSelectedUseItemViewUpdater(UsableItemViewDescriptions usableItemViewDescriptions, BattleCharacterModel serverModel, BattleCharacterEntityView entityView, IRegisterDisposable characterDisposable, CharacterClientModel clientModel, Event soundEvent, CompositeSharedMaterialsProvider materialsProvider)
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

		private void Dispose()
		{
		}
	}
}
