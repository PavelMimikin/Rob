using System;
using System.Numerics;
using Models.References.Builder;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.DefenseBlock;

[BinarySerializable]
public class LocationDefenseBlockDescription : MyEnumItem
{
	public DefenseBlockEntityIds EntityIds { get; }

	public Vector3 Position { get; }

	public InteractDescription InteractDescription { get; }

	public Func<DefenseBlockDescription> DescriptionFunc { get; }

	public DefenseBlockDescription Description => null;

	public LocationDefenseBlockDescription(string id, int index, DefenseBlockEntityIds entityIds, Vector3 position, InteractDescription interactDescription, Func<DefenseBlockDescription> descriptionFunc)
		: base(null, 0)
	{
	}

	public static LocationDefenseBlockDescription New(string id, int index, DefenseBlockEntityIds entityIds, Vector3 position, InteractDescription interactDescription, DefenseBlockDescription description)
	{
		return null;
	}
}
