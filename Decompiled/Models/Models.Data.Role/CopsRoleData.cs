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

namespace Models.Data.Role;

public class CopsRoleData : CompositeData, IRoleData, IData
{
	public LocationSecurityAlarmsData SecurityAlarms { get; }

	public MarksData<EntityMarkData> VigilantNpcCallMapMarks { get; }

	public MapVehiclesData MapCopVehicles { get; }

	public BollardsData Bollards { get; }

	public ChatMessagesData Chat { get; }

	public CopsRoleData(ReadOnlyEnum<LocationSecurityAlarmDescription> securityAlarmDescriptions, ReadOnlyEnum<BattleCharacterSlotDescription> characterSlots, LocationBoundsModel locationBoundsModel, ReadOnlyEnum<LocationBollardDescription> locationBollardDescriptions)
	{
	}
}
