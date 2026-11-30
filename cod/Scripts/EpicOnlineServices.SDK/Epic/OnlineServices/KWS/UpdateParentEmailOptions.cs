using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.KWS
{
	public struct UpdateParentEmailOptions
	{
		public ProductUserId LocalUserId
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
