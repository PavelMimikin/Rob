using System;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime;

public class UMXModifierDescriptor
{
	private static readonly Dictionary<Type, UMXModifierDescriptor> descriptorByType;

	private static readonly Dictionary<string, UMXModifierDescriptor> descriptorByName;

	private static UMXModifierDescriptor[] descriptors;

	private readonly UMXModifierAttribute attribute;

	public Type ModifierType { get; }

	public string Name { get; }

	public virtual string Group { get; }

	public virtual int Priority { get; }

	public virtual string DisplayName { get; }

	public virtual string Description { get; }

	public virtual string DocumentUrl { get; }

	public virtual bool IsBrowsable { get; }

	static UMXModifierDescriptor()
	{
	}

	public UMXModifierDescriptor(UMXModifierAttribute attribute, Type modifierType)
	{
	}

	public static UMXModifierDescriptor GetDescriptor(UMXModifier modifier)
	{
		return null;
	}

	public static UMXModifierDescriptor GetDescriptor(Type modifierType)
	{
		return null;
	}

	public static UMXModifierDescriptor GetDescriptor(string modifierTypeName)
	{
		return null;
	}

	public static UMXModifierDescriptor[] GetDescriptors()
	{
		return null;
	}

	public UMXModifier CreateInstance(UModelerXEditableMesh modelerMesh)
	{
		return null;
	}

	public UMXModifier DeserializeInstance(UModelerXEditableMesh modelerMesh)
	{
		return null;
	}

	public static UMXModifier CreateInstance(Type modifierType, UModelerXEditableMesh modelerMesh)
	{
		return null;
	}

	internal static UMXModifier CreateInstance(string modifierTypeName, UModelerXEditableMesh modelerMesh)
	{
		return null;
	}

	private static string ToModifierName(string modifierTypeName)
	{
		return null;
	}

	private static UMXModifierDescriptor CreateDescriptor(UMXModifierAttribute attribute, Type modifierType)
	{
		return null;
	}
}
