using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;

namespace Models.Messages.CurrencyExchange
{
	public class CurrencyExchangeMessage : Message
	{
		private readonly IPrimitiveData<bool> _isBuying;

		private readonly BattleEntityIdData _entityId;

		private readonly IPrimitiveData<int> _cryptoAmount;

		private readonly IPrimitiveData<int> _periodIndex;

		public bool IsBuying
		{
			get
			{
				return false;
			}
		}

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public int CryptoAmount
		{
			get
			{
				return 0;
			}
		}

		public int PeriodIndex
		{
			get
			{
				return 0;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CurrencyExchangeMessage(bool isBuying, int entityId, int amount, int periodIndex)
		{
		}

		public CurrencyExchangeMessage()
		{
		}
	}
}
