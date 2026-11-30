using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionSearchRemoveParameterOptions
	{
		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }

		public ComparisonOp ComparisonOp
		{
			[IsReadOnly]
			get;
			set; }
	}
}
