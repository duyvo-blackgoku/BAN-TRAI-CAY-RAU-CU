using System.Collections.Concurrent;

namespace VegefoodsApp.Auth
{
    // Lưu trữ token đăng nhập admin trong bộ nhớ (đơn giản, không cần JWT/Identity).
    // Đăng ký dưới dạng Singleton trong Program.cs để dùng chung cho toàn bộ ứng dụng.
    public class AdminTokenStore
    {
        private readonly ConcurrentDictionary<string, DateTime> _tokens = new();
        private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(8);

        public string CreateToken()
        {
            var token = Guid.NewGuid().ToString("N");
            _tokens[token] = DateTime.UtcNow.Add(TokenLifetime);
            return token;
        }

        public bool IsValid(string? token)
        {
            if (string.IsNullOrEmpty(token)) return false;

            if (_tokens.TryGetValue(token, out var expiry))
            {
                if (expiry > DateTime.UtcNow) return true;
                _tokens.TryRemove(token, out _); // hết hạn thì dọn luôn
            }
            return false;
        }

        public void Revoke(string? token)
        {
            if (!string.IsNullOrEmpty(token))
                _tokens.TryRemove(token, out _);
        }
    }
}
