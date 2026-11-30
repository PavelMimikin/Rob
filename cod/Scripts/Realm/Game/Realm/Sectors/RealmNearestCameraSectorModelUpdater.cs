using Core.Updater;
using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmNearestCameraSectorModelUpdater : IUpdater
	{
		private readonly RealmModel _realmModel;

		private readonly RealmGridView _realmGridView;

		private readonly Camera _camera;

		public RealmNearestCameraSectorModelUpdater(RealmModel realmModel, RealmGridView realmGridView, Camera camera)
		{
		}

		public void Update()
		{
		}
	}
}
