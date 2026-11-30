using Core;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Equipment.ThrowableItem;
using Models.Models.BattleCharacterStateModel;
using Models.Models.Emotion;
using Utils.LightProbesManager;

namespace Game.Battle.Entities.BattleCharacter.Equipment
{
	public class CharacterSelectedThrowItemViewUpdater : LODUpdater
	{
		private readonly ThrowableItemViewDescriptions _throwableItemViewDescriptions;

		private readonly IBattleCharacterStateModel _stateModel;

		private readonly EmotionModel _emotionModel;

		private readonly BattleCharacterEntityView _entityView;

		private readonly SelectedItemModel _selectedItem;

		private readonly ThrowItemViewModel _throwItemViewModel;

		private readonly CompositeSharedMaterialsProvider _materialsProvider;

		private readonly AnimationStateAssistant _animationStateAssistant;

		private bool _isVisible;

		public CharacterSelectedThrowItemViewUpdater(ThrowableItemViewDescriptions throwableItemViewDescriptions, IBattleCharacterStateModel stateModel, EmotionModel emotionModel, SelectedItemModel selectedItem, BattleCharacterEntityView entityView, IRegisterDisposable characterDisposable, ThrowItemViewModel throwItemViewModel, CompositeSharedMaterialsProvider materialsProvider)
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
