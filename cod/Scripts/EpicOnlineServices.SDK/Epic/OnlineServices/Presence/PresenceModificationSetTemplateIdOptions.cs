using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct PresenceModificationSetTemplateIdOptions
	{
		public Utf8String TemplateId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
