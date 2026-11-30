using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Logging
{
	public struct LogMessage
	{
		public Utf8String Category
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Message
		{
			[IsReadOnly]
			get;
			set; }

		public LogLevel Level
		{
			[IsReadOnly]
			get;
			set; }
	}
}
