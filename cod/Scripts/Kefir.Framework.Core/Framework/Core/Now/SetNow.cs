namespace Framework.Core.Now
{
	public class SetNow : ISetNow, INow
	{
		private long _time;

		public double Get
		{
			get
			{
				return 0.0;
			}
		}

		public void Set(long time)
		{
		}
	}
}
