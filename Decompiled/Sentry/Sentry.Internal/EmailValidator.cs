using System.Text.RegularExpressions;

namespace Sentry.Internal;

internal static class EmailValidator
{
	private const string EmailPattern = "^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$";

	private static readonly Regex Email;

	public static bool IsValidEmail(string email)
	{
		return false;
	}
}
