using System.Runtime.CompilerServices;
using Game.Global.UI.Map;
using Game.Global.Ui;
using Game.Shared.Models.Screens;
using UnityEngine;

namespace Game.Battle.Achievement
{
	public class AchievementsDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly MapModel _003CMapModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TooltipMarginModel _003CTooltipMargin_003Ek__BackingField;

		public Vector3 EntityPosition { get; private set; }

		public bool HasSelection { get; private set; }

		public string SelectedId { get; private set; }

		public Vector2 SelectedMapPosition { get; private set; }

		public MapModel MapModel
		{
			[CompilerGenerated]
			get
			{
				return _003CMapModel_003Ek__BackingField;
			}
		}

		public TooltipMarginModel TooltipMargin
		{
			[CompilerGenerated]
			get
			{
				return _003CTooltipMargin_003Ek__BackingField;
			}
		}

		public void Open(Vector3 entityPosition)
		{
		}

		public void Select(string id, Vector2 mapPosition)
		{
		}

		public void ClearSelection()
		{
		}
	}
}
