using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Internal;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335;

internal static class MetadataReaderExtensions
{
	[CompilerGenerated]
	private sealed class _003CGetEditAndContinueLogEntries_003Ed__10 : IEnumerable<EditAndContinueLogEntry>, IEnumerable, IEnumerator<EditAndContinueLogEntry>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private EditAndContinueLogEntry _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private MetadataReader reader;

		public MetadataReader _003C_003E3__reader;

		private int _003Crid_003E5__2;

		EditAndContinueLogEntry IEnumerator<EditAndContinueLogEntry>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetEditAndContinueLogEntries_003Ed__10(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<EditAndContinueLogEntry> IEnumerable<EditAndContinueLogEntry>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetEditAndContinueMapEntries_003Ed__11 : IEnumerable<EntityHandle>, IEnumerable, IEnumerator<EntityHandle>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private EntityHandle _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private MetadataReader reader;

		public MetadataReader _003C_003E3__reader;

		private int _003Crid_003E5__2;

		EntityHandle IEnumerator<EntityHandle>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetEditAndContinueMapEntries_003Ed__11(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<EntityHandle> IEnumerable<EntityHandle>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetTypesWithProperties_003Ed__12 : IEnumerable<TypeDefinitionHandle>, IEnumerable, IEnumerator<TypeDefinitionHandle>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TypeDefinitionHandle _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private MetadataReader reader;

		public MetadataReader _003C_003E3__reader;

		private int _003Crid_003E5__2;

		TypeDefinitionHandle IEnumerator<TypeDefinitionHandle>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetTypesWithProperties_003Ed__12(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<TypeDefinitionHandle> IEnumerable<TypeDefinitionHandle>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetTypesWithEvents_003Ed__13 : IEnumerable<TypeDefinitionHandle>, IEnumerable, IEnumerator<TypeDefinitionHandle>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TypeDefinitionHandle _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private MetadataReader reader;

		public MetadataReader _003C_003E3__reader;

		private int _003Crid_003E5__2;

		TypeDefinitionHandle IEnumerator<TypeDefinitionHandle>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetTypesWithEvents_003Ed__13(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<TypeDefinitionHandle> IEnumerable<TypeDefinitionHandle>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public static int GetTableRowCount(this MetadataReader reader, TableIndex tableIndex)
	{
		return 0;
	}

	public static int GetTableRowSize(this MetadataReader reader, TableIndex tableIndex)
	{
		return 0;
	}

	public static int GetTableMetadataOffset(this MetadataReader reader, TableIndex tableIndex)
	{
		return 0;
	}

	private static MemoryBlock GetTableMetadataBlock(this MetadataReader reader, TableIndex tableIndex)
	{
		return default;
	}

	public static int GetHeapSize(this MetadataReader reader, HeapIndex heapIndex)
	{
		return 0;
	}

	public static int GetHeapMetadataOffset(this MetadataReader reader, HeapIndex heapIndex)
	{
		return 0;
	}

	private static MemoryBlock GetMetadataBlock(this MetadataReader reader, HeapIndex heapIndex)
	{
		return default;
	}

	public static UserStringHandle GetNextHandle(this MetadataReader reader, UserStringHandle handle)
	{
		return default;
	}

	public static BlobHandle GetNextHandle(this MetadataReader reader, BlobHandle handle)
	{
		return default;
	}

	public static StringHandle GetNextHandle(this MetadataReader reader, StringHandle handle)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CGetEditAndContinueLogEntries_003Ed__10))]
	public static IEnumerable<EditAndContinueLogEntry> GetEditAndContinueLogEntries(this MetadataReader reader)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetEditAndContinueMapEntries_003Ed__11))]
	public static IEnumerable<EntityHandle> GetEditAndContinueMapEntries(this MetadataReader reader)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetTypesWithProperties_003Ed__12))]
	public static IEnumerable<TypeDefinitionHandle> GetTypesWithProperties(this MetadataReader reader)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetTypesWithEvents_003Ed__13))]
	public static IEnumerable<TypeDefinitionHandle> GetTypesWithEvents(this MetadataReader reader)
	{
		return null;
	}

	public static SignatureTypeKind ResolveSignatureTypeKind(this MetadataReader reader, EntityHandle typeHandle, byte rawTypeKind)
	{
		return SignatureTypeKind.Unknown;
	}
}
