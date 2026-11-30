namespace ClientCore.Utils.SmoothValue
{
	public interface ISmoothValue
	{
		long Value { get; }

		void Update(long targetValue);

		void Update();

		void Reset();

		void Reset(long startValue);
	}
}
