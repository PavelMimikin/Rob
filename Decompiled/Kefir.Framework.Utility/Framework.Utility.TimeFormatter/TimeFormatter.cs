namespace Framework.Utility.TimeFormatter;

public abstract class TimeFormatter : ITimeFormatter
{
	protected abstract string Format();

	public override string ToString()
	{
		return null;
	}
}
