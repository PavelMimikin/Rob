namespace Models.Models.Request;

public class RequestModel<T>
{
	private bool _requested;

	private T _arg;

	public bool IsRequested => false;

	public T Arg => default;

	public void SetRequest(T arg)
	{
	}

	public void Clear()
	{
	}
}
