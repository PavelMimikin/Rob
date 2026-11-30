using Core;
using Core.Updater;
using Game.Global;
using Game.Realm.Sectors;
using Game.Shared.Models;
using Models.References.Location;
using UnityEngine;

namespace Game.Realm.Locations
{
	public class RealmLocationUpdater : IUpdater
	{
		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly RealmModel _realmModel;

		private readonly RealmLocationView _cellsView;

		private readonly LocationDescription _locationDescription;

		private readonly TierViewDescriptions _tierViewDescriptions;

		private bool _isHovered;

		private Color _cellColor;

		public RealmLocationUpdater(GlobalModel globalModel, RealmModel realmModel, RealmLocationView cellsView, LocationDescription description, TierViewDescriptions tierViewDescriptions, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
