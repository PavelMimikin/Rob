using System.Runtime.CompilerServices;
using Game.Global.Ui;
using Game.Shared.Models.Screens;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Realm.Map.InfoPanel.Model
{
	public class InfoPanelDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly TooltipMarginModel _003CMargin_003Ek__BackingField;

		public TooltipMarginModel Margin
		{
			[CompilerGenerated]
			get
			{
				return _003CMargin_003Ek__BackingField;
			}
		}

		public Rect Rect { get; set; }

		public LocalizedString EnterNotification { get; set; }

		public bool? IsPartyEnterPressed { get; set; }
	}
}
