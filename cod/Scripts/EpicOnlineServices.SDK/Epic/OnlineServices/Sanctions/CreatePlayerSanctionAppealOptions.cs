using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sanctions
{
	public struct CreatePlayerSanctionAppealOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public SanctionAppealReason Reason
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ReferenceId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
