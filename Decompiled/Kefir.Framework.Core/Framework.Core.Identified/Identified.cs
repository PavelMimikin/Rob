namespace Framework.Core.Identified;

public abstract class Identified : IIdentified
{
	public string Id { get; }

	protected Identified(string id)
	{
	}
}
