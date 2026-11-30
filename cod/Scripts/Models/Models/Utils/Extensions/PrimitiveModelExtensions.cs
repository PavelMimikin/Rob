using System;
using Framework.Core.Identified;
using Models.Models.PrimitiveModel;

namespace Models.Utils.Extensions
{
	public static class PrimitiveModelExtensions
	{
		public static void SwapValue<T>(this IPrimitiveModel<T> first, IPrimitiveModel<T> second)
		{
		}

		public static bool IsEmpty<T>(this IPrimitiveModel<T> model) where T : class
		{
			return false;
		}

		public static void TrySetValue<T>(this IPrimitiveModel<T> model, T value) where T : IEquatable<T>
		{
		}

		public static void TrySetValue<T>(this IPrimitiveModel<T> model, IIdentified value) where T : class
		{
		}
	}
}
