namespace Common.ReactCore
{
	public interface ICallTrigger
	{
		void Call();
	}
	public interface ICallTrigger<T>
	{
		void Call(T value);
	}
	public interface ICallTrigger<T1, T2>
	{
		void Call(T1 value1, T2 value2);
	}
	public interface ICallTrigger<T1, T2, T3>
	{
		void Call(T1 value1, T2 value2, T3 value3);
	}
}
