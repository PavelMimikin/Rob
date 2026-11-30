using System;
using System.Reflection;

namespace Tripolygon.UModelerX.Runtime
{
	public class UModelerClassicAccessor
	{
		public static Type UModelerClassic;

		public static Type UModelerFaceMigrationData;

		public static MethodInfo UModelerMigration;

		public static bool IsUModelerClassicLibrary()
		{
			return false;
		}

		public static string GetMinorgrationDataJSON(object umodelerClassicObject)
		{
			return null;
		}
	}
}
