using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites
{
	public struct SendCustomInviteOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId[] TargetUserIds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
