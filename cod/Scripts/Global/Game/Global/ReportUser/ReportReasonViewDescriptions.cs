using Core;
using Models.References.Ban;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.ReportUser
{
	public class ReportReasonViewDescriptions : ViewDescriptions<ReportReasonDescription, ReportReasonViewDescription>
	{
		[field: SerializeField]
		public LocalizedString ReportReasonModalHeader { get; private set; }

		[field: SerializeField]
		public Text<string, string>.ReadOnly ReportReasonModalDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString ReportReasonModalSend { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly SettlementNameReportModalDescription { get; private set; }

		[field: SerializeField]
		public LocalizedString SettlementNameReportReasonLabel { get; private set; }
	}
}
