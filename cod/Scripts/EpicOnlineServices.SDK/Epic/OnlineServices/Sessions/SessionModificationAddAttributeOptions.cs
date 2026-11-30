using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionModificationAddAttributeOptions
	{
		public AttributeData? SessionAttribute
		{
			[IsReadOnly]
			get;
			set; }

		public SessionAttributeAdvertisementType AdvertisementType
		{
			[IsReadOnly]
			get;
			set; }
	}
}
