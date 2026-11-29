namespace Framework.Core.Either;

public class Left<TLeft, TRight> : IEither<TLeft, TRight> where TLeft : notnull where TRight : notnull
{
	public TLeft AsLeft { get; }

	public TRight AsRight => default;

	public bool IsLeft => false;

	public bool IsRight => false;

	public Left(TLeft left)
	{
	}
}
