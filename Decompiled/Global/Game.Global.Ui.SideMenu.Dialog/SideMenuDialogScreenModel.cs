using Game.Shared.Models.Screens;

namespace Game.Global.Ui.SideMenu.Dialog;

public class SideMenuDialogScreenModel : ScreenModel
{
	public bool IsReputationInteractable { get; set; }

	public bool IsPartyInteractable { get; set; }

	public bool IsClanInteractable { get; set; }

	public bool IsSkinCenterInteractable { get; set; }

	public bool IsVendorTreeInteractable { get; set; }

	public bool IsLandOwnershipInteractable { get; set; }

	public (bool isActive, bool hasAnimation) CodexIndicator { get; set; }

	public bool HasNewReputationReward { get; set; }

	public bool HasNewMail { get; set; }
}
