using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct GetLastRedeemedEntitlementsCountOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
