using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	public sealed class OnPropertyChangedAttribute : OnPropertyEventAttribute
	{
		public OnPropertyChangedAttribute(string propertyName)
			: base(null)
		{
		}

		protected override string GetPreferredMethodName(PropertyInfo propertyInfo)
		{
			return null;
		}
	}
}
