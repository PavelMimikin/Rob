using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan
{
	public class ClanBattleAppointmentData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CPeriodIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsDefender_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanEmblemDescription> _003CClanEmblem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CStartOffsetIndex_003Ek__BackingField;

		public IPrimitiveData<int> PeriodIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriodIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsDefender
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDefender_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> ClanId
		{
			[CompilerGenerated]
			get
			{
				return _003CClanId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> ClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003CClanTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> ClanName
		{
			[CompilerGenerated]
			get
			{
				return _003CClanName_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanEmblemDescription> ClanEmblem
		{
			[CompilerGenerated]
			get
			{
				return _003CClanEmblem_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> StartOffsetIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CStartOffsetIndex_003Ek__BackingField;
			}
		}
	}
}
