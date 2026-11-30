using System.Runtime.CompilerServices;

namespace Framework.Replication.Data.Primitive
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	public interface IPrimitiveData<T> : IData
	{
		T Value { get; set; }
	}
}
