using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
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
