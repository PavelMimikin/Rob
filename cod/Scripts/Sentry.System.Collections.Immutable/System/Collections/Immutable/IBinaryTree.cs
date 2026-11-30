using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
	[NullableContext(2)]
	internal interface IBinaryTree
	{
		int Height { get; }

		bool IsEmpty { get; }

		int Count { get; }

		IBinaryTree Left { get; }

		IBinaryTree Right { get; }
	}
	[NullableContext(1)]
	internal interface IBinaryTree<out T> : IBinaryTree
	{
		T Value { get; }

		[Nullable(new byte[] { 2, 1 })]
		new IBinaryTree<T> Left { get; }

		[Nullable(new byte[] { 2, 1 })]
		new IBinaryTree<T> Right { get; }
	}
}
