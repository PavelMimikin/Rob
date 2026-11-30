using DevToDev.Core.External.Modules.Analytics;

namespace DevToDev.Core.Internal.Storages.Entries
{
	internal class CurrencyAccrualEntry : DbModel
	{
		public long UserId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public EAccrualType Type
		{
			get
			{
				return EAccrualType.Earned;
			}
			set
			{
			}
		}

		public string Source
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public long Amount
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}
	}
}
