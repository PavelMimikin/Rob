using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Unicode
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class UnicodeRanges
	{
		private static UnicodeRange _none;

		private static UnicodeRange _all;

		private static UnicodeRange _u0000;

		private static UnicodeRange _u0080;

		private static UnicodeRange _u0100;

		private static UnicodeRange _u0180;

		private static UnicodeRange _u0250;

		private static UnicodeRange _u02B0;

		private static UnicodeRange _u0300;

		private static UnicodeRange _u0370;

		private static UnicodeRange _u0400;

		private static UnicodeRange _u0500;

		private static UnicodeRange _u0530;

		private static UnicodeRange _u0590;

		private static UnicodeRange _u0600;

		private static UnicodeRange _u0700;

		private static UnicodeRange _u0750;

		private static UnicodeRange _u0780;

		private static UnicodeRange _u07C0;

		private static UnicodeRange _u0800;

		private static UnicodeRange _u0840;

		private static UnicodeRange _u0860;

		private static UnicodeRange _u0870;

		private static UnicodeRange _u08A0;

		private static UnicodeRange _u0900;

		private static UnicodeRange _u0980;

		private static UnicodeRange _u0A00;

		private static UnicodeRange _u0A80;

		private static UnicodeRange _u0B00;

		private static UnicodeRange _u0B80;

		private static UnicodeRange _u0C00;

		private static UnicodeRange _u0C80;

		private static UnicodeRange _u0D00;

		private static UnicodeRange _u0D80;

		private static UnicodeRange _u0E00;

		private static UnicodeRange _u0E80;

		private static UnicodeRange _u0F00;

		private static UnicodeRange _u1000;

		private static UnicodeRange _u10A0;

		private static UnicodeRange _u1100;

		private static UnicodeRange _u1200;

		private static UnicodeRange _u1380;

		private static UnicodeRange _u13A0;

		private static UnicodeRange _u1400;

		private static UnicodeRange _u1680;

		private static UnicodeRange _u16A0;

		private static UnicodeRange _u1700;

		private static UnicodeRange _u1720;

		private static UnicodeRange _u1740;

		private static UnicodeRange _u1760;

		private static UnicodeRange _u1780;

		private static UnicodeRange _u1800;

		private static UnicodeRange _u18B0;

		private static UnicodeRange _u1900;

		private static UnicodeRange _u1950;

		private static UnicodeRange _u1980;

		private static UnicodeRange _u19E0;

		private static UnicodeRange _u1A00;

		private static UnicodeRange _u1A20;

		private static UnicodeRange _u1AB0;

		private static UnicodeRange _u1B00;

		private static UnicodeRange _u1B80;

		private static UnicodeRange _u1BC0;

		private static UnicodeRange _u1C00;

		private static UnicodeRange _u1C50;

		private static UnicodeRange _u1C80;

		private static UnicodeRange _u1C90;

		private static UnicodeRange _u1CC0;

		private static UnicodeRange _u1CD0;

		private static UnicodeRange _u1D00;

		private static UnicodeRange _u1D80;

		private static UnicodeRange _u1DC0;

		private static UnicodeRange _u1E00;

		private static UnicodeRange _u1F00;

		private static UnicodeRange _u2000;

		private static UnicodeRange _u2070;

		private static UnicodeRange _u20A0;

		private static UnicodeRange _u20D0;

		private static UnicodeRange _u2100;

		private static UnicodeRange _u2150;

		private static UnicodeRange _u2190;

		private static UnicodeRange _u2200;

		private static UnicodeRange _u2300;

		private static UnicodeRange _u2400;

		private static UnicodeRange _u2440;

		private static UnicodeRange _u2460;

		private static UnicodeRange _u2500;

		private static UnicodeRange _u2580;

		private static UnicodeRange _u25A0;

		private static UnicodeRange _u2600;

		private static UnicodeRange _u2700;

		private static UnicodeRange _u27C0;

		private static UnicodeRange _u27F0;

		private static UnicodeRange _u2800;

		private static UnicodeRange _u2900;

		private static UnicodeRange _u2980;

		private static UnicodeRange _u2A00;

		private static UnicodeRange _u2B00;

		private static UnicodeRange _u2C00;

		private static UnicodeRange _u2C60;

		private static UnicodeRange _u2C80;

		private static UnicodeRange _u2D00;

		private static UnicodeRange _u2D30;

		private static UnicodeRange _u2D80;

		private static UnicodeRange _u2DE0;

		private static UnicodeRange _u2E00;

		private static UnicodeRange _u2E80;

		private static UnicodeRange _u2F00;

		private static UnicodeRange _u2FF0;

		private static UnicodeRange _u3000;

		private static UnicodeRange _u3040;

		private static UnicodeRange _u30A0;

		private static UnicodeRange _u3100;

		private static UnicodeRange _u3130;

		private static UnicodeRange _u3190;

		private static UnicodeRange _u31A0;

		private static UnicodeRange _u31C0;

		private static UnicodeRange _u31F0;

		private static UnicodeRange _u3200;

		private static UnicodeRange _u3300;

		private static UnicodeRange _u3400;

		private static UnicodeRange _u4DC0;

		private static UnicodeRange _u4E00;

		private static UnicodeRange _uA000;

		private static UnicodeRange _uA490;

		private static UnicodeRange _uA4D0;

		private static UnicodeRange _uA500;

		private static UnicodeRange _uA640;

		private static UnicodeRange _uA6A0;

		private static UnicodeRange _uA700;

		private static UnicodeRange _uA720;

		private static UnicodeRange _uA800;

		private static UnicodeRange _uA830;

		private static UnicodeRange _uA840;

		private static UnicodeRange _uA880;

		private static UnicodeRange _uA8E0;

		private static UnicodeRange _uA900;

		private static UnicodeRange _uA930;

		private static UnicodeRange _uA960;

		private static UnicodeRange _uA980;

		private static UnicodeRange _uA9E0;

		private static UnicodeRange _uAA00;

		private static UnicodeRange _uAA60;

		private static UnicodeRange _uAA80;

		private static UnicodeRange _uAAE0;

		private static UnicodeRange _uAB00;

		private static UnicodeRange _uAB30;

		private static UnicodeRange _uAB70;

		private static UnicodeRange _uABC0;

		private static UnicodeRange _uAC00;

		private static UnicodeRange _uD7B0;

		private static UnicodeRange _uF900;

		private static UnicodeRange _uFB00;

		private static UnicodeRange _uFB50;

		private static UnicodeRange _uFE00;

		private static UnicodeRange _uFE10;

		private static UnicodeRange _uFE20;

		private static UnicodeRange _uFE30;

		private static UnicodeRange _uFE50;

		private static UnicodeRange _uFE70;

		private static UnicodeRange _uFF00;

		private static UnicodeRange _uFFF0;

		public static UnicodeRange None
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange All
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange BasicLatin
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Latin1Supplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange LatinExtendedA
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange LatinExtendedB
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange IpaExtensions
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange SpacingModifierLetters
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CombiningDiacriticalMarks
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange GreekandCoptic
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Cyrillic
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CyrillicSupplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Armenian
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Hebrew
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Arabic
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Syriac
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange ArabicSupplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Thaana
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange NKo
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Samaritan
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Mandaic
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange SyriacSupplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange ArabicExtendedB
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange ArabicExtendedA
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Devanagari
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Bengali
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Gurmukhi
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Gujarati
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Oriya
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Tamil
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Telugu
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Kannada
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Malayalam
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Sinhala
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Thai
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Lao
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Tibetan
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Myanmar
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Georgian
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange HangulJamo
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Ethiopic
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange EthiopicSupplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Cherokee
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange UnifiedCanadianAboriginalSyllabics
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Ogham
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Runic
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Tagalog
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Hanunoo
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Buhid
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Tagbanwa
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Khmer
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Mongolian
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange UnifiedCanadianAboriginalSyllabicsExtended
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Limbu
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange TaiLe
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange NewTaiLue
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange KhmerSymbols
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Buginese
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange TaiTham
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CombiningDiacriticalMarksExtended
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Balinese
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Sundanese
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Batak
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Lepcha
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange OlChiki
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CyrillicExtendedC
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange GeorgianExtended
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange SundaneseSupplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange VedicExtensions
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange PhoneticExtensions
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange PhoneticExtensionsSupplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CombiningDiacriticalMarksSupplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange LatinExtendedAdditional
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange GreekExtended
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange GeneralPunctuation
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange SuperscriptsandSubscripts
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CurrencySymbols
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CombiningDiacriticalMarksforSymbols
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange LetterlikeSymbols
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange NumberForms
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Arrows
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange MathematicalOperators
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange MiscellaneousTechnical
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange ControlPictures
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange OpticalCharacterRecognition
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange EnclosedAlphanumerics
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange BoxDrawing
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange BlockElements
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange GeometricShapes
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange MiscellaneousSymbols
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Dingbats
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange MiscellaneousMathematicalSymbolsA
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange SupplementalArrowsA
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange BraillePatterns
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange SupplementalArrowsB
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange MiscellaneousMathematicalSymbolsB
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange SupplementalMathematicalOperators
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange MiscellaneousSymbolsandArrows
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Glagolitic
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange LatinExtendedC
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Coptic
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange GeorgianSupplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Tifinagh
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange EthiopicExtended
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CyrillicExtendedA
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange SupplementalPunctuation
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CjkRadicalsSupplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange KangxiRadicals
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange IdeographicDescriptionCharacters
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CjkSymbolsandPunctuation
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Hiragana
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Katakana
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Bopomofo
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange HangulCompatibilityJamo
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Kanbun
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange BopomofoExtended
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CjkStrokes
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange KatakanaPhoneticExtensions
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange EnclosedCjkLettersandMonths
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CjkCompatibility
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CjkUnifiedIdeographsExtensionA
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange YijingHexagramSymbols
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CjkUnifiedIdeographs
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange YiSyllables
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange YiRadicals
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Lisu
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Vai
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CyrillicExtendedB
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Bamum
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange ModifierToneLetters
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange LatinExtendedD
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange SylotiNagri
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CommonIndicNumberForms
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Phagspa
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Saurashtra
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange DevanagariExtended
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange KayahLi
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Rejang
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange HangulJamoExtendedA
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Javanese
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange MyanmarExtendedB
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Cham
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange MyanmarExtendedA
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange TaiViet
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange MeeteiMayekExtensions
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange EthiopicExtendedA
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange LatinExtendedE
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CherokeeSupplement
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange MeeteiMayek
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange HangulSyllables
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange HangulJamoExtendedB
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CjkCompatibilityIdeographs
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange AlphabeticPresentationForms
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange ArabicPresentationFormsA
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange VariationSelectors
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange VerticalForms
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CombiningHalfMarks
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange CjkCompatibilityForms
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange SmallFormVariants
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange ArabicPresentationFormsB
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange HalfwidthandFullwidthForms
		{
			get
			{
				return null;
			}
		}

		public static UnicodeRange Specials
		{
			get
			{
				return null;
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static UnicodeRange CreateEmptyRange([NotNull] ref UnicodeRange range)
		{
			return null;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static UnicodeRange CreateRange([NotNull] ref UnicodeRange range, char first, char last)
		{
			return null;
		}
	}
}
