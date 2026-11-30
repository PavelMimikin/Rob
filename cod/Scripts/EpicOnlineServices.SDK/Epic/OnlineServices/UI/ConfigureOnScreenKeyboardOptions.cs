using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI
{
	public struct ConfigureOnScreenKeyboardOptions
	{
		public OnScreenKeyboardBehavior Behavior
		{
			[IsReadOnly]
			get;
			set; }

		public bool IsDeviceChecksEnabled
		{
			[IsReadOnly]
			get;
			set; }
	}
}
