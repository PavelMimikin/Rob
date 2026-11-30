using Core.Pool;
using Core.Updater;
using Game.Battle.EntityModel.Plot;

namespace Game.Battle.Entities.Plot.Dialog
{
	public class MoneyLaunderingDepositViewUpdater : UpdaterPoolItem, IUpdater
	{
		private const int CurrencyLetterLength = 1;

		private MoneyLaunderingDepositView _view;

		private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel;

		private int _previousValue;

		private string _previousText;

		public MoneyLaunderingDepositViewUpdater Init(MoneyLaunderingDepositView view, ClientMoneyWorkbenchModel clientMoneyWorkbenchModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		private char OnValidateInput(string text, int charindex, char addedChar)
		{
			return '\0';
		}

		protected override void OnUpdate()
		{
		}

		private void ParseInputFieldValue(int maxValue)
		{
		}

		private void ClampCaretPosition()
		{
		}

		private void SetValueClampMax(int value, int maxValue)
		{
		}

		private void SetValue(int value)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
