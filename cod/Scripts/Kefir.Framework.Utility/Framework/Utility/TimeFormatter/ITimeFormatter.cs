using System.Runtime.CompilerServices;

namespace Framework.Utility.TimeFormatter
{
	[NullableContext(1)]
	public interface ITimeFormatter
	{
		new string ToString();
	}
}
