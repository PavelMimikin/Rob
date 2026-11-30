using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct GetOfferCountOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
