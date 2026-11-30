using System;
using System.Runtime.CompilerServices;
using Game.Shared.Models.Screens;

namespace Game.Global.Ui.SideMenu.Dialog
{
	public class SideMenuDialogScreenModel : ScreenModel
	{
		public bool IsReputationInteractable { get; set; }

		public bool IsPartyInteractable { get; set; }

		public bool IsClanInteractable { get; set; }

		public bool IsSkinCenterInteractable { get; set; }

		public bool IsVendorTreeInteractable { get; set; }

		public bool IsLandOwnershipInteractable { get; set; }

		[TupleElementNames(new string[] { "isActive", "hasAnimation" })]
		[field: TupleElementNames(new string[] { "isActive", "hasAnimation" })]
		public ValueTuple<bool, bool> CodexIndicator
		{
			get; [param: TupleElementNames(new string[] { "isActive", "hasAnimation" })]
			set;
		}

		public bool HasNewReputationReward { get; set; }

		public bool HasNewMail { get; set; }
	}
}
