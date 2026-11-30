using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Interact;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class SafeClosePanelDescription
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDoorEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public int DoorEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorEntityId_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public SafeClosePanelDescription(int entityId, int doorEntityId, Vector3 position, InteractDescription interactDescription)
		{
		}
	}
}
