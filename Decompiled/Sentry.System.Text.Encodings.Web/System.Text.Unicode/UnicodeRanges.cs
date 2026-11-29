using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Text.Unicode;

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

	public static UnicodeRange None => null;

	public static UnicodeRange All => null;

	public static UnicodeRange BasicLatin => null;

	public static UnicodeRange Latin1Supplement => null;

	public static UnicodeRange LatinExtendedA => null;

	public static UnicodeRange LatinExtendedB => null;

	public static UnicodeRange IpaExtensions => null;

	public static UnicodeRange SpacingModifierLetters => null;

	public static UnicodeRange CombiningDiacriticalMarks => null;

	public static UnicodeRange GreekandCoptic => null;

	public static UnicodeRange Cyrillic => null;

	public static UnicodeRange CyrillicSupplement => null;

	public static UnicodeRange Armenian => null;

	public static UnicodeRange Hebrew => null;

	public static UnicodeRange Arabic => null;

	public static UnicodeRange Syriac => null;

	public static UnicodeRange ArabicSupplement => null;

	public static UnicodeRange Thaana => null;

	public static UnicodeRange NKo => null;

	public static UnicodeRange Samaritan => null;

	public static UnicodeRange Mandaic => null;

	public static UnicodeRange SyriacSupplement => null;

	public static UnicodeRange ArabicExtendedB => null;

	public static UnicodeRange ArabicExtendedA => null;

	public static UnicodeRange Devanagari => null;

	public static UnicodeRange Bengali => null;

	public static UnicodeRange Gurmukhi => null;

	public static UnicodeRange Gujarati => null;

	public static UnicodeRange Oriya => null;

	public static UnicodeRange Tamil => null;

	public static UnicodeRange Telugu => null;

	public static UnicodeRange Kannada => null;

	public static UnicodeRange Malayalam => null;

	public static UnicodeRange Sinhala => null;

	public static UnicodeRange Thai => null;

	public static UnicodeRange Lao => null;

	public static UnicodeRange Tibetan => null;

	public static UnicodeRange Myanmar => null;

	public static UnicodeRange Georgian => null;

	public static UnicodeRange HangulJamo => null;

	public static UnicodeRange Ethiopic => null;

	public static UnicodeRange EthiopicSupplement => null;

	public static UnicodeRange Cherokee => null;

	public static UnicodeRange UnifiedCanadianAboriginalSyllabics => null;

	public static UnicodeRange Ogham => null;

	public static UnicodeRange Runic => null;

	public static UnicodeRange Tagalog => null;

	public static UnicodeRange Hanunoo => null;

	public static UnicodeRange Buhid => null;

	public static UnicodeRange Tagbanwa => null;

	public static UnicodeRange Khmer => null;

	public static UnicodeRange Mongolian => null;

	public static UnicodeRange UnifiedCanadianAboriginalSyllabicsExtended => null;

	public static UnicodeRange Limbu => null;

	public static UnicodeRange TaiLe => null;

	public static UnicodeRange NewTaiLue => null;

	public static UnicodeRange KhmerSymbols => null;

	public static UnicodeRange Buginese => null;

	public static UnicodeRange TaiTham => null;

	public static UnicodeRange CombiningDiacriticalMarksExtended => null;

	public static UnicodeRange Balinese => null;

	public static UnicodeRange Sundanese => null;

	public static UnicodeRange Batak => null;

	public static UnicodeRange Lepcha => null;

	public static UnicodeRange OlChiki => null;

	public static UnicodeRange CyrillicExtendedC => null;

	public static UnicodeRange GeorgianExtended => null;

	public static UnicodeRange SundaneseSupplement => null;

	public static UnicodeRange VedicExtensions => null;

	public static UnicodeRange PhoneticExtensions => null;

	public static UnicodeRange PhoneticExtensionsSupplement => null;

	public static UnicodeRange CombiningDiacriticalMarksSupplement => null;

	public static UnicodeRange LatinExtendedAdditional => null;

	public static UnicodeRange GreekExtended => null;

	public static UnicodeRange GeneralPunctuation => null;

	public static UnicodeRange SuperscriptsandSubscripts => null;

	public static UnicodeRange CurrencySymbols => null;

	public static UnicodeRange CombiningDiacriticalMarksforSymbols => null;

	public static UnicodeRange LetterlikeSymbols => null;

	public static UnicodeRange NumberForms => null;

	public static UnicodeRange Arrows => null;

	public static UnicodeRange MathematicalOperators => null;

	public static UnicodeRange MiscellaneousTechnical => null;

	public static UnicodeRange ControlPictures => null;

	public static UnicodeRange OpticalCharacterRecognition => null;

	public static UnicodeRange EnclosedAlphanumerics => null;

	public static UnicodeRange BoxDrawing => null;

	public static UnicodeRange BlockElements => null;

	public static UnicodeRange GeometricShapes => null;

	public static UnicodeRange MiscellaneousSymbols => null;

	public static UnicodeRange Dingbats => null;

	public static UnicodeRange MiscellaneousMathematicalSymbolsA => null;

	public static UnicodeRange SupplementalArrowsA => null;

	public static UnicodeRange BraillePatterns => null;

	public static UnicodeRange SupplementalArrowsB => null;

	public static UnicodeRange MiscellaneousMathematicalSymbolsB => null;

	public static UnicodeRange SupplementalMathematicalOperators => null;

	public static UnicodeRange MiscellaneousSymbolsandArrows => null;

	public static UnicodeRange Glagolitic => null;

	public static UnicodeRange LatinExtendedC => null;

	public static UnicodeRange Coptic => null;

	public static UnicodeRange GeorgianSupplement => null;

	public static UnicodeRange Tifinagh => null;

	public static UnicodeRange EthiopicExtended => null;

	public static UnicodeRange CyrillicExtendedA => null;

	public static UnicodeRange SupplementalPunctuation => null;

	public static UnicodeRange CjkRadicalsSupplement => null;

	public static UnicodeRange KangxiRadicals => null;

	public static UnicodeRange IdeographicDescriptionCharacters => null;

	public static UnicodeRange CjkSymbolsandPunctuation => null;

	public static UnicodeRange Hiragana => null;

	public static UnicodeRange Katakana => null;

	public static UnicodeRange Bopomofo => null;

	public static UnicodeRange HangulCompatibilityJamo => null;

	public static UnicodeRange Kanbun => null;

	public static UnicodeRange BopomofoExtended => null;

	public static UnicodeRange CjkStrokes => null;

	public static UnicodeRange KatakanaPhoneticExtensions => null;

	public static UnicodeRange EnclosedCjkLettersandMonths => null;

	public static UnicodeRange CjkCompatibility => null;

	public static UnicodeRange CjkUnifiedIdeographsExtensionA => null;

	public static UnicodeRange YijingHexagramSymbols => null;

	public static UnicodeRange CjkUnifiedIdeographs => null;

	public static UnicodeRange YiSyllables => null;

	public static UnicodeRange YiRadicals => null;

	public static UnicodeRange Lisu => null;

	public static UnicodeRange Vai => null;

	public static UnicodeRange CyrillicExtendedB => null;

	public static UnicodeRange Bamum => null;

	public static UnicodeRange ModifierToneLetters => null;

	public static UnicodeRange LatinExtendedD => null;

	public static UnicodeRange SylotiNagri => null;

	public static UnicodeRange CommonIndicNumberForms => null;

	public static UnicodeRange Phagspa => null;

	public static UnicodeRange Saurashtra => null;

	public static UnicodeRange DevanagariExtended => null;

	public static UnicodeRange KayahLi => null;

	public static UnicodeRange Rejang => null;

	public static UnicodeRange HangulJamoExtendedA => null;

	public static UnicodeRange Javanese => null;

	public static UnicodeRange MyanmarExtendedB => null;

	public static UnicodeRange Cham => null;

	public static UnicodeRange MyanmarExtendedA => null;

	public static UnicodeRange TaiViet => null;

	public static UnicodeRange MeeteiMayekExtensions => null;

	public static UnicodeRange EthiopicExtendedA => null;

	public static UnicodeRange LatinExtendedE => null;

	public static UnicodeRange CherokeeSupplement => null;

	public static UnicodeRange MeeteiMayek => null;

	public static UnicodeRange HangulSyllables => null;

	public static UnicodeRange HangulJamoExtendedB => null;

	public static UnicodeRange CjkCompatibilityIdeographs => null;

	public static UnicodeRange AlphabeticPresentationForms => null;

	public static UnicodeRange ArabicPresentationFormsA => null;

	public static UnicodeRange VariationSelectors => null;

	public static UnicodeRange VerticalForms => null;

	public static UnicodeRange CombiningHalfMarks => null;

	public static UnicodeRange CjkCompatibilityForms => null;

	public static UnicodeRange SmallFormVariants => null;

	public static UnicodeRange ArabicPresentationFormsB => null;

	public static UnicodeRange HalfwidthandFullwidthForms => null;

	public static UnicodeRange Specials => null;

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
