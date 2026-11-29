using System.Runtime.CompilerServices;
using Game.Global.Ui;
using Game.Shared.Models.Screens;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Realm.Map.InfoPanel.Model;

public class InfoPanelDialogModel : ScreenModel
{
	public TooltipMarginModel Margin { get; }

	public Rect Rect
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public LocalizedString EnterNotification { get; set; }

	public bool? IsPartyEnterPressed { get; set; }
}
