using UnityEngine.Localization;

namespace Game.Global.SkinCenter.UI.Models
{
	public class SkinCenterConfirmModel
	{
		public bool IsViewMode
		{
			get
			{
				return false;
			}
		}

		public LocalizedString Requirement { get; set; }

		public bool IsAwaitingConfirmation
		{
			get
			{
				return false;
			}
		}

		public bool IsConfirmationInProgress { get; set; }

		public bool IsConfirmationFailed { get; set; }

		public bool ConfirmTriggered { get; set; }

		public bool ConfirmOnlyCharacterSexTriggered { get; set; }

		public bool CloseOnConfirmed { get; set; }

		public bool CantConfirmed { get; set; }

		public bool BuyForTriggered { get; set; }

		public bool ToReputationTriggered { get; set; }
	}
}
