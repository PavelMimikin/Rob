using System;
using UI.NumberSuffix;

namespace UI
{
	public struct Money : IEquatable<Money>
	{
		public enum Decorator
		{
			None = 0,
			SpecialColor = 1,
			Enough = 2,
			NotEnough = 3
		}

		public long Amount;

		public Sign Sign;

		public Currency Currency;

		public Decorator Decor;

		public NumberSuffixViewDescriptions NumberSuffix;

		public override string ToString()
		{
			return null;
		}

		public bool Equals(Money other)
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
