using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTC
{
	public struct SetSettingOptions
	{
		public Utf8String SettingName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String SettingValue
		{
			[IsReadOnly]
			get;
			set; }
	}
}
