using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Enum;
using Models.Data.Bollard;
using Models.Data.Chat;
using Models.Data.Marks;
using Models.Data.Vehicle;
using Models.Models.LocationBounds;
using Models.References;
using Models.References.Bollard;
using Models.References.SecurityAlarm;

namespace Models.Data.Role
{
	public class CopsRoleData : CompositeData, IRoleData, IData
	{
		[CompilerGenerated]
		private readonly LocationSecurityAlarmsData _003CSecurityAlarms_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MarksData<EntityMarkData> _003CVigilantNpcCallMapMarks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapVehiclesData _003CMapCopVehicles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BollardsData _003CBollards_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChatMessagesData _003CChat_003Ek__BackingField;

		public LocationSecurityAlarmsData SecurityAlarms
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityAlarms_003Ek__BackingField;
			}
		}

		public MarksData<EntityMarkData> VigilantNpcCallMapMarks
		{
			[CompilerGenerated]
			get
			{
				return _003CVigilantNpcCallMapMarks_003Ek__BackingField;
			}
		}

		public MapVehiclesData MapCopVehicles
		{
			[CompilerGenerated]
			get
			{
				return _003CMapCopVehicles_003Ek__BackingField;
			}
		}

		public BollardsData Bollards
		{
			[CompilerGenerated]
			get
			{
				return _003CBollards_003Ek__BackingField;
			}
		}

		public ChatMessagesData Chat
		{
			[CompilerGenerated]
			get
			{
				return _003CChat_003Ek__BackingField;
			}
		}

		public CopsRoleData(ReadOnlyEnum<LocationSecurityAlarmDescription> securityAlarmDescriptions, ReadOnlyEnum<BattleCharacterSlotDescription> characterSlots, LocationBoundsModel locationBoundsModel, ReadOnlyEnum<LocationBollardDescription> locationBollardDescriptions)
		{
		}
	}
}
