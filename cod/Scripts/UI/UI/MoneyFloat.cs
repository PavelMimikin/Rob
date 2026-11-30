using System;

namespace UI
{
	public struct MoneyFloat : IEquatable<MoneyFloat>
	{
		public float Amount;

		public Sign Sign;

		public Currency Currency;

		public Money.Decorator Decor;

		public override string ToString()
		{
			return null;
		}

		public bool Equals(MoneyFloat other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
