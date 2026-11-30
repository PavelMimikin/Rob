using UnityEngine.Localization.SmartFormat.Core.Extensions;
using UnityEngine.Localization.SmartFormat.Extensions;

namespace UI.Plural
{
	public class TPSOPluralFormatter : PluralLocalizationFormatter
	{
		public override bool TryEvaluateFormat(IFormattingInfo formattingInfo)
		{
			return false;
		}
	}
}
