using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Models.Data;
using Models.Models.Camera;
using Models.Models.ShotEvents;
using Models.References.Camera;

namespace Models.Models.Cameras
{
	public class CamerasModel
	{
		private readonly ReadOnlyEnum<LocationCameraDescription> _descriptions;

		private readonly List<CameraModel> _models;

		[CompilerGenerated]
		private readonly ShotEventsModel _003CShotEvents_003Ek__BackingField;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public CameraModel this[int index]
		{
			get
			{
				return null;
			}
		}

		public CameraModel this[LocationCameraDescription description]
		{
			get
			{
				return null;
			}
		}

		public ShotEventsModel ShotEvents
		{
			[CompilerGenerated]
			get
			{
				return _003CShotEvents_003Ek__BackingField;
			}
		}

		public CamerasModel(ReferenceMapData<LocationCameraDescription, CameraData> data, ReadOnlyEnum<LocationCameraDescription> descriptions)
		{
		}

		public void Reset()
		{
		}
	}
}
