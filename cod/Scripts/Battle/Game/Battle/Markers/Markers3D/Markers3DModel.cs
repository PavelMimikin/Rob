using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Markers.Markers3D.Models;

namespace Game.Battle.Markers.Markers3D
{
	public class Markers3DModel
	{
		[CompilerGenerated]
		private readonly HashSet<Marker3DModel> _003CAddList_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<Marker3DModel> _003CRemoveList_003Ek__BackingField;

		public HashSet<Marker3DModel> AddList
		{
			[CompilerGenerated]
			get
			{
				return _003CAddList_003Ek__BackingField;
			}
		}

		public HashSet<Marker3DModel> RemoveList
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveList_003Ek__BackingField;
			}
		}

		public bool HideAllMarkers { get; set; }

		public void Add(Marker3DModel model)
		{
		}

		public void Remove(Marker3DModel model)
		{
		}
	}
}
