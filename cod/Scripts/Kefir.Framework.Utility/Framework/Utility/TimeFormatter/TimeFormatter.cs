using System.Runtime.CompilerServices;

namespace Framework.Utility.TimeFormatter
{
	public abstract class TimeFormatter : ITimeFormatter
	{
		[NullableContext(1)]
		protected abstract string Format();

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}
	}
}
