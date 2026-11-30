using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS
{
	public struct GetPermissionByKeyOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }
	}
}
