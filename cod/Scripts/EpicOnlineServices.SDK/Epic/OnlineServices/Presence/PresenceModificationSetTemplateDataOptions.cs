using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct PresenceModificationSetTemplateDataOptions
	{
		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }

		public PresenceModificationSetTemplateDataOptionsValue Value
		{
			[IsReadOnly]
			get;
			set; }
	}
}
