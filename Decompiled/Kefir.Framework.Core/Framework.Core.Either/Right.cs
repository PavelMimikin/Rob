namespace Framework.Core.Either;

public class Right<TLeft, TRight> : IEither<TLeft, TRight> where TLeft : notnull where TRight : notnull
{
	public TLeft AsLeft => default;

	public TRight AsRight { get; }

	public bool IsLeft => false;

	public bool IsRight => false;

	public Right(TRight right)
	{
	}
}
