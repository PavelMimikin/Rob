using System;
using Models.MathUtils;
using References.Attributes;

namespace Models.References.VigilantNpc;

[BinarySerializable]
public class LocationVigilantNpcDescription
{
	public int EntityId { get; }

	public Func<VigilantNpcDescription> DescriptionFunc { get; }

	public VigilantNpcDescription Description => null;

	public OBB[] ZoneObbs { get; }

	public bool IsCashWithdrawalNpc { get; }

	public LocationVigilantNpcDescription(int entityId, Func<VigilantNpcDescription> descriptionFunc, OBB[] zoneObbs, bool isCashWithdrawalNpc)
	{
	}

	public static LocationVigilantNpcDescription New(int entityId, VigilantNpcDescription description, OBB[] zoneObbs, bool isCashWithdrawalNpc)
	{
		return null;
	}
}
