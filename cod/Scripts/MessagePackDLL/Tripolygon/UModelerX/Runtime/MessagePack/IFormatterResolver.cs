using Tripolygon.UModelerX.Runtime.MessagePack.Formatters;

namespace Tripolygon.UModelerX.Runtime.MessagePack
{
	public interface IFormatterResolver
	{
		IMessagePackFormatter<T> GetFormatter<T>();
	}
}
