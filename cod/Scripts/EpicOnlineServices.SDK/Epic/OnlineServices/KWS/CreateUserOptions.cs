using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS
{
	public struct CreateUserOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DateOfBirth
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ParentEmail
		{
			[IsReadOnly]
			get;
			set; }
	}
}
