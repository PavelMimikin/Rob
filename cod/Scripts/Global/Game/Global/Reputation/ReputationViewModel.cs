using System.Collections.Generic;
using Content.Disposable;
using Models.References.GlobalProgression;

namespace Game.Global.Reputation
{
	public class ReputationViewModel
	{
		public readonly Dictionary<ImprisonmentAwardItemDescription, IDisposableContent<ReputationRewardView>> ItemsDisposableContent;

		private ImprisonmentAwardItemDescription _currentAwardItemDescription;

		public ReputationRewardView ActiveRewardView { get; private set; }

		public int AwardSetIndex { get; private set; }

		public int SectionIndex { get; private set; }

		public bool IsScrollToFinalRewardRequested { get; set; }

		public string NotificationText { get; set; }

		public ImprisonmentAwardItemDescription CurrentAwardItemDescription
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
