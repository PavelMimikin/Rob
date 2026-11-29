using System.Collections.Generic;
using System.Collections.Immutable;

namespace System.Reflection.Metadata.Ecma335;

internal sealed class ControlFlowBuilder
{
	internal readonly struct BranchInfo
	{
		internal readonly int ILOffset = 0;

		internal readonly LabelHandle Label = default;

		private readonly byte _opCode = 0;

		internal ILOpCode OpCode => ILOpCode.Nop;

		internal BranchInfo(int ilOffset, LabelHandle label, ILOpCode opCode)
		{
		}

		internal int GetBranchDistance(ImmutableArray<int>.Builder labels, ILOpCode branchOpCode, int branchILOffset, bool isShortBranch)
		{
			return 0;
		}
	}

	internal readonly struct ExceptionHandlerInfo(ExceptionRegionKind kind, LabelHandle tryStart, LabelHandle tryEnd, LabelHandle handlerStart, LabelHandle handlerEnd, LabelHandle filterStart, EntityHandle catchType)
	{
		public readonly ExceptionRegionKind Kind = ExceptionRegionKind.Catch;

		public readonly LabelHandle TryStart = default;

		public readonly LabelHandle TryEnd = default;

		public readonly LabelHandle HandlerStart = default;

		public readonly LabelHandle HandlerEnd = default;

		public readonly LabelHandle FilterStart = default;

		public readonly EntityHandle CatchType = default;
	}

	private readonly ImmutableArray<BranchInfo>.Builder _branches;

	private readonly ImmutableArray<int>.Builder _labels;

	private ImmutableArray<ExceptionHandlerInfo>.Builder _lazyExceptionHandlers;

	internal IEnumerable<BranchInfo> Branches => null;

	internal IEnumerable<int> Labels => null;

	internal int BranchCount => 0;

	internal int ExceptionHandlerCount => 0;

	internal void Clear()
	{
	}

	internal LabelHandle AddLabel()
	{
		return default;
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
