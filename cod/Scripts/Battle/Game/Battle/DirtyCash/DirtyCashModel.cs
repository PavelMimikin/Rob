namespace Game.Battle.DirtyCash
{
	public class DirtyCashModel
	{
		private int? _amount;

		public int ChangedAmount { get; private set; }

		public int LaunderingAmount { get; private set; }

		public int Value
		{
			get
			{
				return 0;
			}
		}

		public bool HasAmount
		{
			get
			{
				return false;
			}
		}

		public void SetAmount(int? amount)
		{
		}

		public void AddChangedAmount(int value)
		{
		}

		public void AddAmount(int value)
		{
		}

		public void SetLaunderingAmount(int amount)
		{
		}

		public void ResetChangedAmount()
		{
		}
	}
}
