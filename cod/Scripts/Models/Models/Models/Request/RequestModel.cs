namespace Models.Models.Request
{
	public class RequestModel<T>
	{
		private bool _requested;

		private T _arg;

		public bool IsRequested
		{
			get
			{
				return false;
			}
		}

		public T Arg
		{
			get
			{
				return default(T);
			}
		}

		public void SetRequest(T arg)
		{
		}

		public void Clear()
		{
		}
	}
}
