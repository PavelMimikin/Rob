using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct SetDisplayPreferenceOptions
	{
		public NotificationLocation NotificationLocation
		{
			[IsReadOnly]
			get;
			set; }
	}
}
