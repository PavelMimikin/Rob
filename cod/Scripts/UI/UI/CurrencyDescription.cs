using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using UI.NumberSuffix;

namespace UI
{
	public static class CurrencyDescription
	{
		private const char DirtyCash = '$';

		private const char CleanMoney = '⒤';

		private const char Crypto = '⒩';

		private const char CopSalary = 'ⓒ';

		private const char Chip = 'ⓝ';

		private const char BattlePass = '\ue007';

		private static readonly bool[] _letterBeforeValues;

		private static readonly char[] _currencyLetters;

		[TupleElementNames(new string[] { "opener", "closer" })]
		private static readonly ValueTuple<string, string>[,] _currencyDecorators;

		private static readonly CultureInfo _currencyCulture;

		private static readonly StringBuilder _stringBuilder;

		static CurrencyDescription()
		{
		}

		public static string ConvertMoneyToString(Money money)
		{
			return null;
		}

		public static int ConvertMoneyStringToInt(Currency currency, string text)
		{
			return 0;
		}

		public static string ConvertMoneyToStringWithOutDecoration(Money money)
		{
			return null;
		}

		public static string ConvertMoneyToString(MoneyFloat money)
		{
			return null;
		}

		public static char GetCurrencyLetter(Currency currency)
		{
			return '\0';
		}

		private static bool IsWholeValueDecorator(Money.Decorator decorator)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Money AsMoney(this int amount, Currency currency, Money.Decorator decorator = Money.Decorator.None, Sign sign = Sign.None, NumberSuffixViewDescriptions numberSuffix = null)
		{
			return default(Money);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MoneyFloat AsMoney(this float amount, Currency currency, Money.Decorator decorator = Money.Decorator.None, Sign sign = Sign.None)
		{
			return default(MoneyFloat);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Money AsMoney(this long amount, Currency currency, Money.Decorator decorator = Money.Decorator.None, Sign sign = Sign.None, NumberSuffixViewDescriptions numberSuffix = null)
		{
			return default(Money);
		}
	}
}
