using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	public sealed class OnPropertyChangingAttribute : OnPropertyEventAttribute
	{
		public OnPropertyChangingAttribute(string propertyName)
			: base(null)
		{
		}

		protected override string GetPreferredMethodName(PropertyInfo propertyInfo)
		{
			return null;
		}
	}
}
