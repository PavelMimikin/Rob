using System.Collections.Generic;

namespace UnityEngine.Localization.SmartFormat.Utilities
{
	public static class PluralRules
	{
		public delegate int PluralRuleDelegate(decimal value, int pluralCount);

		public static readonly Dictionary<string, PluralRuleDelegate> IsoLangToDelegate;

		private static PluralRuleDelegate Singular
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate DualOneOther
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate DualWithZero
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate DualFromZeroToTwo
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate TripleOneTwoOther
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate RussianSerboCroatian
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Arabic
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Breton
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Czech
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Welsh
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Manx
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Langi
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Lithuanian
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Latvian
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Macedonian
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Moldavian
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Maltese
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Polish
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Romanian
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Tachelhit
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Slovak
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate Slovenian
		{
			get
			{
				return null;
			}
		}

		private static PluralRuleDelegate CentralMoroccoTamazight
		{
			get
			{
				return null;
			}
		}

		public static PluralRuleDelegate GetPluralRule(string twoLetterIsoLanguageName)
		{
			return null;
		}

		private static bool Between(this decimal value, decimal min, decimal max)
		{
			return false;
		}
	}
}
