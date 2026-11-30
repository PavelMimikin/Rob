using Game.Global.UI.Map;

namespace Game.Battle.Map
{
	public class MapConfigModel
	{
		private readonly MapDialogModel _mapDialogModel;

		public readonly MapConfigVariance FullScreen;

		public readonly MapConfigVariance Minimap;

		public readonly MapModel MapModel;

		public bool IsMinimap
		{
			get
			{
				return false;
			}
		}

		public MapConfigVariance Config
		{
			get
			{
				return null;
			}
		}

		public IMapMarkerModel InfoModel
		{
			get
			{
				return null;
			}
		}

		public MapConfigModel(MapDialogModel mapDialogModel)
		{
		}
	}
}
