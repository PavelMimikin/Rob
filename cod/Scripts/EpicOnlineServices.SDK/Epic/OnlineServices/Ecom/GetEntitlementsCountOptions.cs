using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Ecom
{
	public struct GetEntitlementsCountOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
