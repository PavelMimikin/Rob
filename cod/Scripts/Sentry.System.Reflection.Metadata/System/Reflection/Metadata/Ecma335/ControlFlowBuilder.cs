using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.Metadata.Ecma335
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class ControlFlowBuilder
	{
		[NullableContext(0)]
		[IsReadOnly]
		internal struct BranchInfo
		{
			internal readonly int ILOffset;

			internal readonly LabelHandle Label;

			private readonly byte _opCode;

			internal ILOpCode OpCode
			{
				get
				{
					return ILOpCode.Nop;
				}
			}

			internal BranchInfo(int ilOffset, LabelHandle label, ILOpCode opCode)
			{
				ILOffset = 0;
				Label = default(LabelHandle);
				_opCode = 0;
			}

			[NullableContext(1)]
			internal int GetBranchDistance(System.Collections.Immutable.ImmutableArray<int>.Builder labels, ILOpCode branchOpCode, int branchILOffset, bool isShortBranch)
			{
				return 0;
			}
		}

		[NullableContext(0)]
		[IsReadOnly]
		internal struct ExceptionHandlerInfo
		{
			public readonly ExceptionRegionKind Kind;

			public readonly LabelHandle TryStart;

			public readonly LabelHandle TryEnd;

			public readonly LabelHandle HandlerStart;

			public readonly LabelHandle HandlerEnd;

			public readonly LabelHandle FilterStart;

			public readonly EntityHandle CatchType;

			public ExceptionHandlerInfo(ExceptionRegionKind kind, LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd, LabelHandle filterStart, EntityHandle catchType)
			{
				Kind = ExceptionRegionKind.Catch;
				TryStart = default(LabelHandle);
				TryEnd = default(LabelHandle);
				HandlerStart = default(LabelHandle);
				HandlerEnd = default(LabelHandle);
				FilterStart = default(LabelHandle);
				CatchType = default(EntityHandle);
			}
		}

		private readonly System.Collections.Immutable.ImmutableArray<BranchInfo>.Builder _branches;

		private readonly System.Collections.Immutable.ImmutableArray<int>.Builder _labels;

		private System.Collections.Immutable.ImmutableArray<ExceptionHandlerInfo>.Builder _lazyExceptionHandlers;

		internal IEnumerable<BranchInfo> Branches
		{
			get
			{
				return null;
			}
		}

		internal IEnumerable<int> Labels
		{
			get
			{
				return null;
			}
		}

		internal int BranchCount
		{
			get
			{
				return 0;
			}
		}

		internal int ExceptionHandlerCount
		{
			get
			{
				return 0;
			}
		}

		internal void Clear()
		{
		}

		internal LabelHandle AddLabel()
		{
			return default(LabelHandle);
		}

		internal void AddBranch(int ilOffset, LabelHandle label, ILOpCode opCode)
		{
		}

		internal void MarkLabel(int ilOffset, LabelHandle label)
		{
		}

		private int GetLabelOffsetChecked(LabelHandle label)
		{
			return 0;
		}

		private void ValidateLabel(LabelHandle label, string parameterName)
		{
		}

		public void AddFinallyRegion(LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd)
		{
		}

		public void AddFaultRegion(LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd)
		{
		}

		public void AddCatchRegion(LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd, EntityHandle catchType)
		{
		}

		public void AddFilterRegion(LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd, LabelHandle filterStart)
		{
		}

		private void AddExceptionRegion(ExceptionRegionKind kind, LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd, LabelHandle filterStart = default(LabelHandle), EntityHandle catchType = default(EntityHandle))
		{
		}

		internal void CopyCodeAndFixupBranches(BlobBuilder srcBuilder, BlobBuilder dstBuilder)
		{
		}

		internal void SerializeExceptionTable(BlobBuilder builder)
		{
		}

		private bool HasSmallExceptionRegions()
		{
			return false;
		}
	}
}
