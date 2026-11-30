using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Formatters
{
	public sealed class QeueueFormatter<T> : CollectionFormatterBase<T, Queue<T>, Enumerator<T>, Queue<T>>
	{
		protected override int? GetCount(Queue<T> sequence)
		{
			return null;
		}

		protected override void Add(Queue<T> collection, int index, T value)
		{
		}

		protected override Queue<T> Create(int count)
		{
			return null;
		}

		protected override Enumerator<T> GetSourceEnumerator(Queue<T> source)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Enumerator<T>);
		}

		protected override Queue<T> Complete(Queue<T> intermediateCollection)
		{
			return null;
		}
	}
}
