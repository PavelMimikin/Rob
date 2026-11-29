namespace Models.Models.EventModel;

public class EventModel : IEventModel
{
	private bool _invoked;

	public bool Invoked => false;

	public void Invoke()
	{
	}

	public void Clear()
	{
	}
}
