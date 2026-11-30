using Core.Updater;
using Game.Locations;
using Models.References.HideObject;
using Models.References.Location;

namespace Game.Battle.HideObject
{
	public class PlayerHideObjectAnimationUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly LocationDescription _location;

		private readonly LocationHideObjectDescription _locationHideObjectDescription;

		private readonly HideObjectView _view;

		private bool _isHidden;

		private bool _isInited;

		public PlayerHideObjectAnimationUpdater(HideObjectView view, LocationHideObjectDescription locationHideObjectDescription, IBattleEntitiesModel battleEntitiesModel, LocationDescription location)
		{
		}

		public void Update()
		{
		}
	}
}
