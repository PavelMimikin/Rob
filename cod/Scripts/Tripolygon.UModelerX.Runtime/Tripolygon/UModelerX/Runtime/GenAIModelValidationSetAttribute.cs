using System.Collections;
using Tripolygon.UModeler.Models;

namespace Tripolygon.UModelerX.Runtime
{
	internal class GenAIModelValidationSetAttribute : ValidationSetAttribute
	{
		public static void SetModels(string[] models)
		{
		}

		public override IEnumerable GetItems()
		{
			return null;
		}

		public override object Check(object value)
		{
			return null;
		}
	}
}
