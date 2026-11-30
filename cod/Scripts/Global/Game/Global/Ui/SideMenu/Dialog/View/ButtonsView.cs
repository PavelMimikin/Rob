using System;
using UI;
using UnityEngine;

namespace Game.Global.UI.SideMenu.Dialog.View
{
	[Serializable]
	public class ButtonsView
	{
		[field: SerializeField]
		public CompositeButtonView Reputation { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView ReputationIndicator { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Settings { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Party { get; private set; }

		[field: SerializeField]
		public CompositeButtonView LeaveGame { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Clan { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Codex { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView CodexIndicator { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Mail { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView MailIndicator { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SkinCenter { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView SkinCenterIndicator { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CopyPublicId { get; private set; }

		[field: SerializeField]
		public CompositeButtonView VendorTree { get; private set; }

		[field: SerializeField]
		public NewContentIndicatorView VendorTreeIndicator { get; private set; }

		[field: SerializeField]
		public CompositeButtonView LandOwnership { get; private set; }
	}
}
