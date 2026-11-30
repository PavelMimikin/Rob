using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct DataRecord
	{
		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Value
		{
			[IsReadOnly]
			get;
			set; }
	}
}
