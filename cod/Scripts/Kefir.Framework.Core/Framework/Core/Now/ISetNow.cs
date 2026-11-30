namespace Framework.Core.Now
{
	public interface ISetNow : INow
	{
		void Set(long time);
	}
}
