using System;
using Game.Global.Ui;
using Game.Shared.Models.Screens;

namespace Game.Battle.Map;

public class MapDialogModel : ScreenModel
{
	public Nullable StartPosition { get; set; }

	public Nullable MarkerPosition { get; set; }

	public IMapMarkerModel MapInfoModel { get; set; }

	public IMapMarkerModel InfoModel { get; set; }

	public MapObjectivesModel MapObjectivesModel { get; }

	public TooltipMarginModel Margin { get; }
}
