
using System;
using System.Runtime.Caching;
using System.Security.Cryptography;
using System.Text;

namespace SmartHealthcareWeb.Helpers
{
    public static class LoginAttemptHelper
    {
        private const int MaxAttempts = 5;
        private const int LockoutMinutes = 15;

        private static readonly MemoryCache Cache =
            MemoryCache.Default;

        private static readonly object SyncLock =
            new object();

        private class AttemptState
        {
            public int FailedAttempts { get; set; }
        }

        private static string GetCacheKey(
            string identifier)
        {
            string normalizedIdentifier =
                (identifier ?? "")
                    .Trim()
                    .ToLowerInvariant();

            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(
                    normalizedIdentifier);

                return "LoginAttempts_" +
                    Convert.ToBase64String(
                        sha.ComputeHash(bytes));
            }
        }

        public static bool IsBlocked(
            string identifier)
        {
            string key = GetCacheKey(identifier);

            lock (SyncLock)
            {
                var state =
                    Cache.Get(key) as AttemptState;

                return state != null &&
                    state.FailedAttempts >= MaxAttempts;
            }
        }

        public static bool RegisterFailure(
            string identifier)
        {
            string key = GetCacheKey(identifier);

            lock (SyncLock)
            {
                var state =
                    Cache.Get(key) as AttemptState;

                if (state == null)
                {
                    state = new AttemptState
                    {
                        FailedAttempts = 0
                    };

                    Cache.Set(
                        key,
                        state,
                        DateTimeOffset.UtcNow.AddMinutes(
                            LockoutMinutes));
                }

                state.FailedAttempts++;

                return state.FailedAttempts >= MaxAttempts;
            }
        }

        public static void ClearAttempts(
            string identifier)
        {
            string key = GetCacheKey(identifier);

            lock (SyncLock)
            {
                Cache.Remove(key);
            }
        }
    }
}
