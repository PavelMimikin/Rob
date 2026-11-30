using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.HoldingCell;

namespace Models.Data.HoldingCell
{
	public class HoldingCellData : CompositeData
	{
		[CompilerGenerated]
		private readonly HoldingCellDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLastReleaseTs_003Ek__BackingField;

		public HoldingCellDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LastReleaseTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLastReleaseTs_003Ek__BackingField;
			}
		}

		public HoldingCellData(HoldingCellDescription description)
		{
		}
	}
}
