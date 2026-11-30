namespace Common.ReactCore
{
	public interface ISetProperty<in T>
	{
		T Value { set; }
	}
}
