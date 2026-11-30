using System.Reflection;

namespace Tripolygon.UModeler.Models.Descriptors
{
	public class MoveSnapDescriptor : UMPropertyDescriptorFloatArray
	{
		private float[] defaultMoveSnaps;

		public override object DefaultValue
		{
			get
			{
				return null;
			}
		}

		public MoveSnapDescriptor(PropertyInfo propertyInfo)
			: base(null)
		{
		}
	}
}
