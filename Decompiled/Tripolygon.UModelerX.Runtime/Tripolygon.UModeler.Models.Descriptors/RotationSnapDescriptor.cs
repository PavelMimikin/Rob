using System.Reflection;

namespace Tripolygon.UModeler.Models.Descriptors;

public class RotationSnapDescriptor : UMPropertyDescriptorFloatArray
{
	private float[] defaultRotationSnaps;

	public override object DefaultValue => null;

	public RotationSnapDescriptor(PropertyInfo propertyInfo)
		: base(null)
	{
	}
}
