using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters
{
	public sealed class StackFormatter<T> : CollectionFormatterBase<T, T[], Enumerator<T>, Stack<T>>
	{
		protected override int? GetCount(Stack<T> sequence)
		{
			return null;
		}

		protected override void Add(T[] collection, int index, T value)
		{
		}

		protected override T[] Create(int count)
		{
			return null;
		}

		protected override Enumerator<T> GetSourceEnumerator(Stack<T> source)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Enumerator<T>);
		}

		protected override Stack<T> Complete(T[] intermediateCollection)
		{
			return null;
		}
	}
}
