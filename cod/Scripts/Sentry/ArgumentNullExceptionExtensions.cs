using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

[NullableContext(2)]
[Nullable(0)]
internal static class ArgumentNullExceptionExtensions
{
	[SpecialName]
	public sealed class _003CG_003E_0024E6188BA5B951F1F7AA9135E0EBB76F2B
	{
		[SpecialName]
		public static class _003CM_003E_002496F0261AC622664B8B003966835C0332
		{
		}

		[ExtensionMarker("<M>$96F0261AC622664B8B003966835C0332")]
		public static void ThrowIfNull([NotNull] object argument, [CallerArgumentExpression("argument")] string paramName = null)
		{
		}
	}

	public static void ThrowIfNull([NotNull] object argument, [CallerArgumentExpression("argument")] string paramName = null)
	{
	}

	[DoesNotReturn]
	private static void Throw(string paramName)
	{
	}
}
