using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.Camera;
using Models.Models.ShotEvents;
using Models.References.Camera;

namespace Models.Models.Cameras;

public class CamerasModel
{
	private readonly ReadOnlyEnum<LocationCameraDescription> _descriptions;

	private readonly List<CameraModel> _models;

	public int Count => 0;

	public CameraModel this[int index] => null;

	public CameraModel this[LocationCameraDescription description] => null;

	public ShotEventsModel ShotEvents { get; }

	public CamerasModel(ReferenceMapData<LocationCameraDescription, CameraData> data, ReadOnlyEnum<LocationCameraDescription> descriptions)
	{
	}

	public void Reset()
	{
	}
}
