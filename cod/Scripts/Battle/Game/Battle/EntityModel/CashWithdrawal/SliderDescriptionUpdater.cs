using Core.Updater;
using Game.Global.ModalDialog;
using UI;

namespace Game.Battle.EntityModel.CashWithdrawal
{
	public class SliderDescriptionUpdater : IUpdater
	{
		private readonly SliderInputFieldModel _model;

		private readonly Text<Money, bool> _description;

		private readonly int _maxAmount;

		public SliderDescriptionUpdater(SliderInputFieldModel model, Text<Money, bool> description, int maxAmount)
		{
		}

		public void Update()
		{
		}
	}
}
