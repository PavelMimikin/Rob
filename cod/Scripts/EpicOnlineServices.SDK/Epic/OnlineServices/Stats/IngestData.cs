using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Stats
{
	public struct IngestData
	{
		public Utf8String StatName
		{
			[IsReadOnly]
			get;
			set; }

		public int IngestAmount
		{
			[IsReadOnly]
			get;
			set; }
	}
}
