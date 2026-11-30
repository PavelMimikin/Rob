using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan
{
	public class ClanBattleBetData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsActive_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CPeriodIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanEmblemDescription> _003CEmblem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CStartOffsetIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CAmount_003Ek__BackingField;

		public IPrimitiveData<bool> IsActive
		{
			[CompilerGenerated]
			get
			{
				return _003CIsActive_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> PeriodIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriodIndex_003Ek__BackingField;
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

		public IPrimitiveData<string> ClanName
		{
			[CompilerGenerated]
			get
			{
				return _003CClanName_003Ek__BackingField;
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

		public IPrimitiveData<ClanEmblemDescription> Emblem
		{
			[CompilerGenerated]
			get
			{
				return _003CEmblem_003Ek__BackingField;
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

		public IPrimitiveData<int> Amount
		{
			[CompilerGenerated]
			get
			{
				return _003CAmount_003Ek__BackingField;
			}
		}
	}
}
