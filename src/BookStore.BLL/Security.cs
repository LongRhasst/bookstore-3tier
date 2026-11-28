using System;
using System.Security.Cryptography;
using BookStore.DAL;
using BookStore.DTO;

namespace BookStore.BLL
{
    /// <summary>Lỗi nghiệp vụ, thông báo hiển thị trực tiếp cho người dùng.</summary>
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }

    public enum Permission { ViewBooks, ManageBooks, ImportStock, Sell, ViewRevenue, ViewStock, ViewBestSellers, ManageUsers }

    public static class PasswordHasher
    {
        private const int Iterations = 100000;

        public static string Hash(string password)
        {
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            return Iterations + ":" + Convert.ToBase64String(salt) + ":" +
                   Convert.ToBase64String(Derive(password, salt, Iterations));
        }

        public static bool Verify(string password, string stored)
        {
            var parts = stored.Split(':');
            if (parts.Length != 3) return false;
            byte[] expected = Convert.FromBase64String(parts[2]);
            byte[] actual = Derive(password, Convert.FromBase64String(parts[1]), int.Parse(parts[0]));
            int diff = expected.Length ^ actual.Length;
            for (int i = 0; i < expected.Length && i < actual.Length; i++) diff |= expected[i] ^ actual[i];
            return diff == 0;
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return kdf.GetBytes(32);
        }
    }

    /// <summary>Phiên đăng nhập. Mọi dịch vụ đều kiểm tra quyền qua lớp này.</summary>
    public class Session
    {
        public User CurrentUser { get; private set; }

        public void SignIn(User user) { CurrentUser = user; }
        public void SignOut() { CurrentUser = null; }

        public bool Can(Permission permission)
        {
            if (CurrentUser == null) return false;
            switch (CurrentUser.Role)
            {
                case Role.Admin:
                    return true;
                case Role.Warehouse:
                    return permission == Permission.ViewBooks || permission == Permission.ManageBooks ||
                           permission == Permission.ImportStock || permission == Permission.ViewStock;
                case Role.Sales:
                    return permission == Permission.ViewBooks || permission == Permission.Sell ||
                           permission == Permission.ViewStock || permission == Permission.ViewBestSellers;
                default:
                    return false;
            }
        }

        public User Require(Permission permission)
        {
            if (!Can(permission)) throw new BusinessException("Bạn không có quyền thực hiện chức năng này.");
            return CurrentUser;
        }
    }

    public class AuthService
    {
        private readonly UserDal users;
        private readonly Session session;

        public AuthService(UserDal users, Session session) { this.users = users; this.session = session; }

        public User Login(string username, string password)
        {
            var user = users.FindByUsername((username ?? "").Trim());
            if (user == null || !user.IsActive || !PasswordHasher.Verify(password ?? "", user.PasswordHash))
                throw new BusinessException("Sai tên đăng nhập, mật khẩu hoặc tài khoản đã bị khóa.");
            session.SignIn(user);
            return user;
        }

        public void Logout() { session.SignOut(); }

        public void ChangePassword(string oldPassword, string newPassword)
        {
            if (session.CurrentUser == null) throw new BusinessException("Chưa đăng nhập.");
            var user = users.Find(session.CurrentUser.UserId);
            if (!PasswordHasher.Verify(oldPassword ?? "", user.PasswordHash))
                throw new BusinessException("Mật khẩu cũ không đúng.");
            Validate.Password(newPassword);
            users.SetPassword(user.UserId, PasswordHasher.Hash(newPassword));
        }
    }
}
