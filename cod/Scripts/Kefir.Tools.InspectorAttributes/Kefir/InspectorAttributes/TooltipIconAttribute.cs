using UnityEngine;

namespace Kefir.InspectorAttributes
{
	public class TooltipIconAttribute : PropertyAttribute
	{
		public readonly string Tooltip;

		public readonly string Url;

		public TooltipIconAttribute(string tooltip, string url = null)
		{
		}
	}
}
