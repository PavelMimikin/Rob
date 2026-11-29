using Game.Global.UI.Map;

namespace Game.Battle.Map;

public class MapConfigModel
{
	private readonly MapDialogModel _mapDialogModel;

	public readonly MapConfigVariance FullScreen;

	public readonly MapConfigVariance Minimap;

	public readonly MapModel MapModel;

	public bool IsMinimap => false;

	public MapConfigVariance Config => null;

	public IMapMarkerModel InfoModel => null;

	public MapConfigModel(MapDialogModel mapDialogModel)
	{
	}
}
