using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Builder;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.DefenseBlock
{
	[BinarySerializable]
	public class LocationDefenseBlockDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly DefenseBlockEntityIds _003CEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<DefenseBlockDescription> _003CDescriptionFunc_003Ek__BackingField;

		public DefenseBlockEntityIds EntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityIds_003Ek__BackingField;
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

		public Func<DefenseBlockDescription> DescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionFunc_003Ek__BackingField;
			}
		}

		public DefenseBlockDescription Description
		{
			get
			{
				return null;
			}
		}

		public LocationDefenseBlockDescription(string id, int index, DefenseBlockEntityIds entityIds, Vector3 position, InteractDescription interactDescription, Func<DefenseBlockDescription> descriptionFunc)
			: base(null, 0)
		{
		}

		public static LocationDefenseBlockDescription New(string id, int index, DefenseBlockEntityIds entityIds, Vector3 position, InteractDescription interactDescription, DefenseBlockDescription description)
		{
			return null;
		}
	}
}
