using Game.Battle.Entities.Plot.Dialog;
using Models.Models.LaunderingRules;

namespace Game.Battle.EntityModel.Plot
{
	public class ClientMoneyWorkbenchModel
	{
		public LaunderingState LaunderingState { get; set; }

		public int MaxDirtyCashAmount { get; set; }

		public int TakeDirtyCashLimit { get; set; }

		public MoneyLaunderingDialogView.TabsState TabsState { get; set; }
	}
}
