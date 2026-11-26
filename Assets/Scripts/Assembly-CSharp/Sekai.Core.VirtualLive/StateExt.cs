namespace Sekai.Core.VirtualLive
{
	public static class StateExt
	{
		public static long CalculateLiveTime(this IState[] states, float fadeOffset)
		{
			if (states.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				long num3 = 0L;
				long duration;
				while (true)
				{
					duration = states[(nint)num].Duration;
					if (num2 + 1 >= states.Length)
					{
						break;
					}
					ulong num4 = (uint)(num2 + 1);
					int num5 = num2 + 1;
					long num6;
					if (((num2 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0) == double.PositiveInfinity)
					{
						num6 = long.MinValue;
					}
					else
					{
						double num7 = ((num2 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0);
						num6 = ((num7 == num7) ? ((num7 < 9.223372036854776E+18) ? ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue) : long.MaxValue) : 0L);
					}
					num3 = num6 + num3 + duration;
					num2 = num5;
					num = (long)num4;
				}
				long num8;
				if (((num2 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0) == double.PositiveInfinity)
				{
					num8 = long.MinValue;
				}
				else
				{
					double num9 = ((num2 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0);
					num8 = ((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue)));
				}
				return num8 + num3 + duration;
			}
			return 0L;
		}

		public static int CalculateCurrentStateIndex(this IState[] states, long liveElapsedTime, float fadeOffset)
		{
			int num = states.Length;
			if (num < 1)
			{
				return num;
			}
			long num2 = 0L;
			long num3 = liveElapsedTime;
			int num4 = 0;
			int num9;
			while (true)
			{
				IState state = states[(nint)num2];
				long num5 = state.Duration;
				long num6 = num3;
				long num7;
				if (((num4 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0) == double.PositiveInfinity)
				{
					num7 = long.MinValue;
				}
				else
				{
					double num8 = ((num4 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0);
					num7 = ((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue)));
				}
				if (num5 > num6 - num7)
				{
					return num4;
				}
				long duration = state.Duration;
				num9 = states.Length;
				if (num4 + 1 >= num9)
				{
					break;
				}
				ulong num10 = (uint)(num4 + 1);
				long num11 = num3;
				long num12;
				if (((num4 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0) == double.PositiveInfinity)
				{
					num12 = long.MinValue;
				}
				else
				{
					double num13 = ((num4 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0);
					num12 = ((num13 == num13) ? ((num13 < 9.223372036854776E+18) ? ((num13 > -9.223372036854776E+18) ? ((long)num13) : long.MinValue) : long.MaxValue) : 0L);
				}
				long num14 = num11 - num12 - duration;
				num4++;
				num3 = num14;
				num2 = (long)num10;
			}
			return num9;
		}

		public static long CalculateCurrentStateTime(this IState[] states, long liveElapsedTime, float fadeOffset)
		{
			if (states.Length < 1)
			{
				return liveElapsedTime;
			}
			long num = 0L;
			long num2 = liveElapsedTime;
			int num3 = 0;
			long duration;
			while (true)
			{
				IState state = states[(nint)num];
				long num4 = state.Duration;
				long num5 = num2;
				long num6;
				if (((num3 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0) == double.PositiveInfinity)
				{
					num6 = long.MinValue;
				}
				else
				{
					double num7 = ((num3 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0);
					num6 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue)));
				}
				if (num4 > num5 - num6)
				{
					long num8 = num2;
					long num9;
					if (((num3 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0) == double.PositiveInfinity)
					{
						num9 = long.MinValue;
					}
					else
					{
						double num10 = ((num3 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0);
						num9 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue)));
					}
					return num8 - num9;
				}
				duration = state.Duration;
				if (num3 + 1 >= states.Length)
				{
					break;
				}
				ulong num11 = (uint)(num3 + 1);
				long num12 = num2;
				long num13;
				if (((num3 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0) == double.PositiveInfinity)
				{
					num13 = long.MinValue;
				}
				else
				{
					double num14 = ((num3 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0);
					num13 = ((num14 == num14) ? ((num14 < 9.223372036854776E+18) ? ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue) : long.MaxValue) : 0L);
				}
				long num15 = num12 - num13 - duration;
				num3++;
				num2 = num15;
				num = (long)num11;
			}
			long num16 = num2;
			long num17;
			if (((num3 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0) == double.PositiveInfinity)
			{
				num17 = long.MinValue;
			}
			else
			{
				double num18 = ((num3 != 0) ? ((double)(fadeOffset * 1000f)) : 0.0);
				num17 = ((num18 != num18) ? 0L : ((!(num18 < 9.223372036854776E+18)) ? long.MaxValue : ((num18 > -9.223372036854776E+18) ? ((long)num18) : long.MinValue)));
			}
			return num16 - num17 - duration;
		}
	}
}
