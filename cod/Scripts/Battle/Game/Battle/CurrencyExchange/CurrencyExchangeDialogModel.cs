using System.Collections.Generic;
using Game.Shared.Models.Screens;

namespace Game.Battle.CurrencyExchange
{
	public class CurrencyExchangeDialogModel : ScreenModel
	{
		public readonly List<int> Rates;

		public int EntityId { get; private set; }

		public bool IsBuying { get; set; }

		public bool IsDailyGraph { get; set; }

		public int Amount { get; set; }

		public int AvailableAmountByLimit { get; set; }

		public int AvailableAmountByBankAccount { get; set; }

		public bool IsBuyAvailable { get; set; }

		public bool IsSellAvailable { get; set; }

		public long NextInfoRequestTs { get; set; }

		public long BuyStartTs { get; set; }

		public long SellStartTs { get; set; }

		public float RatePercentage { get; set; }

		public int AvailableAmount
		{
			get
			{
				return 0;
			}
		}

		public bool IsExchangeAvailable
		{
			get
			{
				return false;
			}
		}

		public void Open(int entityId)
		{
		}

		public void Close()
		{
		}

		public void ForceNextInfoRequest()
		{
		}
	}
}
