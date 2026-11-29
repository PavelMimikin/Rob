namespace Models.Utils.Data.Option;

public class Option
{
	private byte Value { get; }

	protected Option(byte value)
	{
	}

	public static bool Match<TPolicy>(TPolicy a, TPolicy b) where TPolicy : Option
	{
		return false;
	}
}
