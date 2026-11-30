using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct PropertyAccessors
	{
		private readonly int _getterRowId;

		private readonly int _setterRowId;

		private readonly System.Collections.Immutable.ImmutableArray<System.Reflection.Metadata.MethodDefinitionHandle> _others;

		public System.Reflection.Metadata.MethodDefinitionHandle Getter
		{
			get
			{
				return default(System.Reflection.Metadata.MethodDefinitionHandle);
			}
		}

		public System.Reflection.Metadata.MethodDefinitionHandle Setter
		{
			get
			{
				return default(System.Reflection.Metadata.MethodDefinitionHandle);
			}
		}

		public System.Collections.Immutable.ImmutableArray<System.Reflection.Metadata.MethodDefinitionHandle> Others
		{
			get
			{
				return default(System.Collections.Immutable.ImmutableArray<System.Reflection.Metadata.MethodDefinitionHandle>);
			}
		}

		internal PropertyAccessors(int getterRowId, int setterRowId, System.Collections.Immutable.ImmutableArray<System.Reflection.Metadata.MethodDefinitionHandle> others)
		{
			_getterRowId = 0;
			_setterRowId = 0;
			_others = default(System.Collections.Immutable.ImmutableArray<System.Reflection.Metadata.MethodDefinitionHandle>);
		}
	}
}
