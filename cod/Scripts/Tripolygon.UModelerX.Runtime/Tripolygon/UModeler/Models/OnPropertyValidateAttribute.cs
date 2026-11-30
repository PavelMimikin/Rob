using System.Reflection;

namespace Tripolygon.UModeler.Models
{
	public sealed class OnPropertyValidateAttribute : OnPropertyEventAttribute
	{
		public OnPropertyValidateAttribute(string propertyName)
			: base(null)
		{
		}

		protected override string GetPreferredMethodName(PropertyInfo propertyInfo)
		{
			return null;
		}
	}
}
