using System.Reflection;

namespace Tripolygon.UModeler.Models.Descriptors;

public class MoveSnapDescriptor : UMPropertyDescriptorFloatArray
{
	private float[] defaultMoveSnaps;

	public override object DefaultValue => null;

	public MoveSnapDescriptor(PropertyInfo propertyInfo)
		: base(null)
	{
	}
}
