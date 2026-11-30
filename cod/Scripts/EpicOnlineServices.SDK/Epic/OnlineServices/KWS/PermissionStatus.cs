using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS
{
	public struct PermissionStatus
	{
		public Utf8String Name
		{
			[IsReadOnly]
			get;
			set; }

		public KWSPermissionStatus Status
		{
			[IsReadOnly]
			get;
			set; }
	}
}
