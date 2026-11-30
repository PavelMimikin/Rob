using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.SkinCenter.UI.Views
{
	public class SkinCenterDialogRequirement : SkinCenterContainerView
	{
		[field: SerializeField]
		public LocalizeStringEvent Notification { get; private set; }
	}
}
