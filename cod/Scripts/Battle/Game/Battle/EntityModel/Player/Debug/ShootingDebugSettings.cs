namespace Game.Battle.EntityModel.Player.Debug
{
	public static class ShootingDebugSettings
	{
		private sealed class BoolPref
		{
			private readonly string _key;

			public bool Value
			{
				get
				{
					return false;
				}
				set
				{
				}
			}

			public BoolPref(string name)
			{
			}
		}

		public const float MinTracerLifetime = 0.1f;

		private const string KeyPrefix = "TPSO.ShootingDebug.";

		private const float DefaultTracerLifetime = 3f;

		private static readonly BoolPref Spread;

		private static readonly BoolPref ReloadTimer;

		private static readonly BoolPref AimDistance;

		private static readonly BoolPref Tracers;

		private static readonly BoolPref Recoil;

		private static readonly BoolPref ShotBlock;

		public static bool SpreadEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool ReloadTimerEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool AimDistanceEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool TracersEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool RecoilEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool ShotBlockEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static float TracerLifetime
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}
	}
}
