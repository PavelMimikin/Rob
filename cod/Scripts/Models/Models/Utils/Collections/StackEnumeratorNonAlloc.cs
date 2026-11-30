using System.Collections.Generic;

namespace Models.Utils.Collections
{
	public class StackEnumeratorNonAlloc<T>
	{
		private readonly Stack<T> _stack;

		public StackEnumeratorNonAlloc(Stack<T> stack)
		{
		}

		public Enumerator<T> GetEnumerator()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Enumerator<T>);
		}
	}
}
