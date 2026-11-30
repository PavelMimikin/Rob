using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct IsUserInSessionOptions
	{
		public Utf8String SessionName
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
