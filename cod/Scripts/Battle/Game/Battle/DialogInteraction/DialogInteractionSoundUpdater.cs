using System.Collections.Generic;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.Sounds;

namespace Game.Battle.DialogInteraction
{
	public class DialogInteractionSoundUpdater : IUpdater
	{
		private readonly DialogInteractionSoundModel _soundModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IReadOnlyDictionary<int, BattleCharacterEntityView> _characterEntityViews;

		private readonly BattleCharacterSexSoundEnumViewDescriptions _soundViewDescriptions;

		public DialogInteractionSoundUpdater(DialogInteractionSoundModel soundModel, IBattleEntitiesModel battleEntitiesModel, IReadOnlyDictionary<int, BattleCharacterEntityView> characterEntityViews, BattleCharacterSexSoundEnumViewDescriptions soundViewDescriptions)
		{
		}

		public void Update()
		{
		}
	}
}
