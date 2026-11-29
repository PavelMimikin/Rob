namespace Framework.Replication.Data.Primitive;

public interface IPrimitiveData<T> : IData
{
	T? Value { get; set; }
}
