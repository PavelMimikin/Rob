using System;
using UnityEngine.Localization;
using UnityEngine.Localization.SmartFormat.Core.Extensions;

[Serializable]
[DisplayName("PaletteColor Formatter", null)]
public class PaletteColorLocalizationFormatter : FormatterBase
{
	private const string _textGroup = "Text/";

	public override string[] DefaultNames
	{
		get
		{
			return null;
		}
	}

	public override bool TryEvaluateFormat(IFormattingInfo formattingInfo)
	{
		return false;
	}
}
