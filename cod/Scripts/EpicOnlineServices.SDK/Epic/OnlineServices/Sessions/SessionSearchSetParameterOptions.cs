using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionSearchSetParameterOptions
	{
		public AttributeData? Parameter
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
