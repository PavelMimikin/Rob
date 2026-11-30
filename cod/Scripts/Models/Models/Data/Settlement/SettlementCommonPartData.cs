using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement
{
	public class SettlementCommonPartData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSpotsPresetIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003COwnerPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003COwnerClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsSectorHasOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsCentralSectorHasOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasOwner_003Ek__BackingField;

		public IPrimitiveData<int> SpotsPresetIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSpotsPresetIndex_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> OwnerPublicId
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> OwnerNickname
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerNickname_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> OwnerClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003COwnerClanTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsSectorHasOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CIsSectorHasOwner_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsCentralSectorHasOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCentralSectorHasOwner_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CHasOwner_003Ek__BackingField;
			}
		}
	}
}
