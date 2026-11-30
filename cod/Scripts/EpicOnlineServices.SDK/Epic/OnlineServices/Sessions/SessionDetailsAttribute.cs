using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionDetailsAttribute
	{
		public AttributeData? Data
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
