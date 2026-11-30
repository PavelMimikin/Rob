using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct AttributeData
	{
		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }

		public AttributeDataValue Value
		{
			[IsReadOnly]
			get;
			set; }
	}
}
