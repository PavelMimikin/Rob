using System.Runtime.CompilerServices;

namespace Framework.Core.Either
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IEither<out TLeft, out TRight>
	{
		TLeft AsLeft { get; }

		TRight AsRight { get; }

		bool IsLeft { get; }

		bool IsRight { get; }
	}
}
