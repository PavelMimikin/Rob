using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct PresenceModificationSetRawRichTextOptions
	{
		public Utf8String RichText
		{
			[IsReadOnly]
			get;
			set; }
	}
}
