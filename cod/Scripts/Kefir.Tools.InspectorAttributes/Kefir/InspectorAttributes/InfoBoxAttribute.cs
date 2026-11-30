using System;

namespace Kefir.InspectorAttributes
{
	[AttributeUsage(AttributeTargets.Class)]
	public class InfoBoxAttribute : Attribute
	{
		public readonly string Message;

		public readonly KMessageType Type;

		public readonly string Url;

		public InfoBoxAttribute(string message, KMessageType type = KMessageType.Info, string url = null)
		{
		}
	}
}
