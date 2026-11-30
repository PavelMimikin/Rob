using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata
{
	[IsReadOnly]
	[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
	internal struct SequencePoint : IEquatable<System.Reflection.Metadata.SequencePoint>
	{
		public const int HiddenLine = 16707566;

		[CompilerGenerated]
		private readonly System.Reflection.Metadata.DocumentHandle _003CDocument_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003COffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStartLine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CEndLine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStartColumn_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CEndColumn_003Ek__BackingField;

		public System.Reflection.Metadata.DocumentHandle Document
		{
			[CompilerGenerated]
			get
			{
				return _003CDocument_003Ek__BackingField;
			}
		}

		public int Offset
		{
			[CompilerGenerated]
			get
			{
				return _003COffset_003Ek__BackingField;
			}
		}

		public int StartLine
		{
			[CompilerGenerated]
			get
			{
				return _003CStartLine_003Ek__BackingField;
			}
		}

		public int EndLine
		{
			[CompilerGenerated]
			get
			{
				return _003CEndLine_003Ek__BackingField;
			}
		}

		public int StartColumn
		{
			[CompilerGenerated]
			get
			{
				return _003CStartColumn_003Ek__BackingField;
			}
		}

		public int EndColumn
		{
			[CompilerGenerated]
			get
			{
				return _003CEndColumn_003Ek__BackingField;
			}
		}

		public bool IsHidden
		{
			get
			{
				return false;
			}
		}

		internal SequencePoint(System.Reflection.Metadata.DocumentHandle document, int offset)
		{
			_003CDocument_003Ek__BackingField = default(System.Reflection.Metadata.DocumentHandle);
			_003COffset_003Ek__BackingField = 0;
			_003CStartLine_003Ek__BackingField = 0;
			_003CEndLine_003Ek__BackingField = 0;
			_003CStartColumn_003Ek__BackingField = 0;
			_003CEndColumn_003Ek__BackingField = 0;
		}

		internal SequencePoint(System.Reflection.Metadata.DocumentHandle document, int offset, int startLine, ushort startColumn, int endLine, ushort endColumn)
		{
			_003CDocument_003Ek__BackingField = default(System.Reflection.Metadata.DocumentHandle);
			_003COffset_003Ek__BackingField = 0;
			_003CStartLine_003Ek__BackingField = 0;
			_003CEndLine_003Ek__BackingField = 0;
			_003CStartColumn_003Ek__BackingField = 0;
			_003CEndColumn_003Ek__BackingField = 0;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(System.Reflection.Metadata.SequencePoint other)
		{
			return false;
		}

		private string GetDebuggerDisplay()
		{
			return null;
		}
	}
}
