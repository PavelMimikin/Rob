using System.Runtime.CompilerServices;

namespace Framework.Utility.TimeFormatter
{
	[NullableContext(1)]
	[Nullable(0)]
	public class DateTimeFormatter : TimeFormatter
	{
		private readonly string _format;

		public DateTimeFormatter(string format)
		{
		}

		protected override string Format()
		{
			return null;
		}
	}
}
