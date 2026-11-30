using Core.Updater;
using Game.Locations;
using Models.References.HideObject;

namespace Game.Battle.HideObject
{
	public class CharacterHideObjectInteractionUpdater : IUpdater
	{
		private readonly HideObjectViewsDictionaryModel _hideObjectViewsDictionaryModel;

		private readonly HideAndSeekNotificationModel _notificationModel;

		private readonly HideObjectViewDescriptions _viewDescriptions;

		public CharacterHideObjectInteractionUpdater(BattleModel battleModel, HideObjectViewsDictionaryModel hideObjectViewsDictionaryModel, HideObjectViewDescriptions hideObjectViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private void PlaySound(LocationHideObjectDescription locationHideObjectDescription, HideObjectView view)
		{
		}
	}
}
