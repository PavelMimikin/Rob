using UI;
using UnityEngine;

namespace Game.Realm.Map.InfoPanel
{
	public class RealmInfoTwoButtonsEnterView : RealmInfoModuleView
	{
		[field: SerializeField]
		public ClickableButtonWithLoadingView SoloButtonView { get; private set; }

		[field: SerializeField]
		public ClickableButtonWithLoadingView PartyButtonView { get; private set; }
	}
}
