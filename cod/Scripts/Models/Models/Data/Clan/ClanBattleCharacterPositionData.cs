using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;

namespace Models.Data.Clan
{
	public class ClanBattleCharacterPositionData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CZ_003Ek__BackingField;

		public IPrimitiveData<int> X
		{
			[CompilerGenerated]
			get
			{
				return _003CX_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Z
		{
			[CompilerGenerated]
			get
			{
				return _003CZ_003Ek__BackingField;
			}
		}

		public ClanBattleCharacterPositionData(LocationBoundsModel locationBoundsModel)
		{
		}
	}
}
