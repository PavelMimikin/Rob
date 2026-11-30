using System.Runtime.CompilerServices;

namespace System.Text.Encodings.Web
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class JavaScriptEncoder : TextEncoder
	{
		public static JavaScriptEncoder Default
		{
			get
			{
				return null;
			}
		}
	}
}
