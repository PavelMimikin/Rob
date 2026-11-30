using System.Runtime.CompilerServices;
using Models.References;
using UnityEngine;

namespace Game.Battle.Markers
{
	[IsReadOnly]
	public struct PingMarkerInfo
	{
		[CompilerGenerated]
		private readonly PingMarkTypeDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Transform _003CPosition_003Ek__BackingField;

		public PingMarkTypeDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public Transform Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public PingMarkerInfo(PingMarkTypeDescription description, Transform position)
		{
			_003CDescription_003Ek__BackingField = null;
			_003CPosition_003Ek__BackingField = null;
		}
	}
}
