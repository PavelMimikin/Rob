using UnityEngine.Localization.SmartFormat.Core.Extensions;
using UnityEngine.Localization.SmartFormat.Extensions;

namespace UI.Conditional
{
	public class TPSOConditionalFormatter : ConditionalFormatter
	{
		public override bool TryEvaluateFormat(IFormattingInfo formattingInfo)
		{
			return false;
		}
	}
}
