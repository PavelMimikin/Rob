using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class EmailValidator
	{
		private const string EmailPattern = "^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$";

		private static readonly Regex Email;

		public static bool IsValidEmail(string email)
		{
			return false;
		}
	}
}
