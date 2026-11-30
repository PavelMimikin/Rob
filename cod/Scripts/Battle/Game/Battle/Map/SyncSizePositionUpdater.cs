using Core.Updater;
using Game.Global.UI.Map;
using UnityEngine;

namespace Game.Battle.Map
{
	internal class SyncSizePositionUpdater : IUpdater
	{
		private readonly MapDialogView _dialogView;

		private readonly MapConfigModel _mapConfigModel;

		private readonly MapSizeModel _mapSizeModel;

		private readonly MapPosition _centerPosition;

		public SyncSizePositionUpdater(MapDialogView dialogView, MapConfigModel mapConfigModel, MapSizeModel mapSizeModel)
		{
		}

		public void Update()
		{
		}

		private Vector2 GetCenterPosition()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
