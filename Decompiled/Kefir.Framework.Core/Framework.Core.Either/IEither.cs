namespace Framework.Core.Either;

public interface IEither<out TLeft, out TRight> where TLeft : notnull where TRight : notnull
{
	TLeft AsLeft { get; }

	TRight AsRight { get; }

	bool IsLeft { get; }

	bool IsRight { get; }
}
