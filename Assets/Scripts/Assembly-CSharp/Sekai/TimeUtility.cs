using System;

namespace Sekai
{
	public class TimeUtility
	{
		private static readonly DateTime UNIX_EPOCH = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		private static readonly TimeSpan JST_OFFSET = TimeSpan.FromHours(9);

		public static DateTime GetCurrentTime() => DateTime.UtcNow + JST_OFFSET;

		public static long GetCurrentTimestamp() => (long)(DateTime.UtcNow - UNIX_EPOCH).TotalMilliseconds;

		public static DateTime TimestampToDateTime(long timestamp) => UNIX_EPOCH.AddMilliseconds(timestamp) + JST_OFFSET;

		public static long DateTimeToTimestamp(DateTime dateTime) => (long)(dateTime - JST_OFFSET - UNIX_EPOCH).TotalMilliseconds;

		public static bool IsPassedCurrentTime(long passedAt) => GetCurrentTimestamp() >= passedAt;
		public static bool IsPassedTime(long checkAt, long passedAt) => passedAt <= checkAt;
		public static bool IsWithinCurrentTime(long startAt, long endAt) => IsWithinTime(GetCurrentTimestamp(), startAt, endAt);
		public static bool IsWithinTime(long checkAt, long startAt, long endAt)
		{
			if (endAt == 0L) return startAt != 0L && startAt <= checkAt;
			return startAt <= checkAt && endAt > checkAt;
		}
		public static bool IsWithinTime(long checkAt, long startAt, long? endAt)
			=> endAt.HasValue ? IsWithinTime(checkAt, startAt, endAt.Value) : startAt <= checkAt;

		public static long SecToTimestamp(int sec) => sec * 1000L;
		public static long MinuteToTimestamp(int minute) => minute * 60L * 1000L;
		public static long HourToTimestamp(int hour) => hour * 3600L * 1000L;
		public static long TimestampToSec(long timestamp) => timestamp / 1000L;
		public static long TimestampToMinute(long timestamp) => timestamp / 60000L;
		public static long TimestampToHour(long timestamp) => timestamp / 3600000L;
		public static long TimestampToDay(long timestamp) => timestamp / 86400000L;
	}
}
