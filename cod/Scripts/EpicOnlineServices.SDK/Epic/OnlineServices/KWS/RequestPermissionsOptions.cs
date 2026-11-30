using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS
{
	public struct RequestPermissionsOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] PermissionKeys
		{
			[IsReadOnly]
			get;
			set; }
	}
}
