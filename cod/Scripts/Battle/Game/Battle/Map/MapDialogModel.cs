using System.Runtime.CompilerServices;
using Game.Global.Ui;
using Game.Shared.Models.Screens;
using UnityEngine;

namespace Game.Battle.Map
{
	public class MapDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly MapObjectivesModel _003CMapObjectivesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TooltipMarginModel _003CMargin_003Ek__BackingField;

		public Vector2? StartPosition { get; set; }

		public Vector3? MarkerPosition { get; set; }

		public IMapMarkerModel MapInfoModel { get; set; }

		public IMapMarkerModel InfoModel { get; set; }

		public MapObjectivesModel MapObjectivesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapObjectivesModel_003Ek__BackingField;
			}
		}

		public TooltipMarginModel Margin
		{
			[CompilerGenerated]
			get
			{
				return _003CMargin_003Ek__BackingField;
			}
		}
	}
}
