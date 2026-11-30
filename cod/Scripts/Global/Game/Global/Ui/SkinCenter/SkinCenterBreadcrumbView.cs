using Game.Global.SkinCenter.UI.Views;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterBreadcrumbView : SkinCenterContainerView
	{
		[field: SerializeField]
		public CompositeButtonView Back { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent BackLevelTitle { get; set; }

		[field: SerializeField]
		public LocalizeStringEvent LastLevelTitle { get; set; }
	}
}
