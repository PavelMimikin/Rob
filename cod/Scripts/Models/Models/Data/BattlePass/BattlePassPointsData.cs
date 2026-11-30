using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.BattlePass;

namespace Models.Data.BattlePass
{
	public class BattlePassPointsData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<BattlePassDescription> _003CBattlePass_003Ek__BackingField;

		public IPrimitiveData<int> Points
		{
			[CompilerGenerated]
			get
			{
				return _003CPoints_003Ek__BackingField;
			}
		}

		public IPrimitiveData<BattlePassDescription> BattlePass
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePass_003Ek__BackingField;
			}
		}
	}
}
