using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	internal struct EventAccessors
	{
		private readonly int _adderRowId;

		private readonly int _removerRowId;

		private readonly int _raiserRowId;

		private readonly System.Collections.Immutable.ImmutableArray<System.Reflection.Metadata.MethodDefinitionHandle> _others;

		public System.Reflection.Metadata.MethodDefinitionHandle Adder
		{
			get
			{
				return default(System.Reflection.Metadata.MethodDefinitionHandle);
			}
		}

		public System.Reflection.Metadata.MethodDefinitionHandle Remover
		{
			get
			{
				return default(System.Reflection.Metadata.MethodDefinitionHandle);
			}
		}

		public System.Reflection.Metadata.MethodDefinitionHandle Raiser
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

		internal EventAccessors(int adderRowId, int removerRowId, int raiserRowId, System.Collections.Immutable.ImmutableArray<System.Reflection.Metadata.MethodDefinitionHandle> others)
		{
			_adderRowId = 0;
			_removerRowId = 0;
			_raiserRowId = 0;
			_others = default(System.Collections.Immutable.ImmutableArray<System.Reflection.Metadata.MethodDefinitionHandle>);
		}
	}
}
