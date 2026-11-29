using System.Runtime.CompilerServices;
using Game.Global.UI.Map;
using Game.Global.Ui;
using Game.Shared.Models.Screens;
using UnityEngine;

namespace Game.Battle.Achievement;

public class AchievementsDialogModel : ScreenModel
{
	public Vector3 EntityPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool HasSelection { get; private set; }

	public string SelectedId { get; private set; }

	public Vector2 SelectedMapPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public MapModel MapModel { get; }

	public TooltipMarginModel TooltipMargin { get; }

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
