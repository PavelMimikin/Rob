using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionModificationRemoveAttributeOptions
	{
		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }
	}
}
