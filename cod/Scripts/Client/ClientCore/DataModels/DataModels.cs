using System.Runtime.CompilerServices;
using ClientCore.DataModel;
using ClientCore.Models.BattleEntityDataModels;
using Framework.Core.BinaryStream;
using Framework.Core.Collections;
using Framework.Replication.Data;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;
using Models.Models.BattleData;
using Models.References.Battle;

namespace ClientCore.DataModels
{
	public class DataModels : IDataModels
	{
		private readonly IReadBinarySerializer _fromSerializer;

		private readonly IReadBinarySerializer _updateSerializer;

		private readonly IWriteBinarySerializer _writeSerializer;

		private readonly IPooledBinaryWriteStream _writeStream;

		[CompilerGenerated]
		private readonly IBattleEntityDataModels _003CBattleEntityDataModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataModel _003CWorldDataModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataModel _003CPlayerBattleDataModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataModel _003CPlayerCharacterDataModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataModel _003CPlayerPartyDataModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<PlayerRoleDescription, IDataModel> _003CRoleDataModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataModel _003CWorldSettingsOverrideDataModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataModel _003CShooterDataModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataModel _003CSettlementDataModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataModel _003CClanBattleDataModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDataModel _003CClanBattleTeamPositionsDataModel_003Ek__BackingField;

		public IBattleEntityDataModels BattleEntityDataModels
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleEntityDataModels_003Ek__BackingField;
			}
		}

		public IDataModel WorldDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldDataModel_003Ek__BackingField;
			}
		}

		public IDataModel PlayerBattleDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerBattleDataModel_003Ek__BackingField;
			}
		}

		public IDataModel PlayerCharacterDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerCharacterDataModel_003Ek__BackingField;
			}
		}

		public IDataModel PlayerPartyDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerPartyDataModel_003Ek__BackingField;
			}
		}

		public ReadOnly.Dictionary<PlayerRoleDescription, IDataModel> RoleDataModels
		{
			[CompilerGenerated]
			get
			{
				return _003CRoleDataModels_003Ek__BackingField;
			}
		}

		public IDataModel WorldSettingsOverrideDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CWorldSettingsOverrideDataModel_003Ek__BackingField;
			}
		}

		public IDataModel ShooterDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShooterDataModel_003Ek__BackingField;
			}
		}

		public IDataModel SettlementDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementDataModel_003Ek__BackingField;
			}
		}

		public IDataModel ClanBattleDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleDataModel_003Ek__BackingField;
			}
		}

		public IDataModel ClanBattleTeamPositionsDataModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClanBattleTeamPositionsDataModel_003Ek__BackingField;
			}
		}

		public DataModels(IBattleData battleData, IData playerBattleData, IData playerCharacterData, IData playerPartyData, IData clanBattleTeamPositionsData)
		{
		}

		private IDataModel BuildDataModel(bool isPredictable, IData data)
		{
			return null;
		}
	}
}
