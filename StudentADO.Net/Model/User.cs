using Microsoft.Data.SqlClient;

namespace StudentADO.Net.Model
{
    public class AppUser
    {
        public int UserId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string? PasswordHash { get; set; }
        public string Role { get; set; } = "Student";
        public string? Gender { get; set; }
        public string? Designation { get; set; }
        public string? Department { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime DateOfBirth { get; set; } = DateTime.MinValue;
        public bool IsActive { get; set; } = true;
        public string? ProfilePicUrl { get; set; }

        // ✅ Computed Age property (auto calculated)
        public int Age
        {
            get
            {
                if (DateOfBirth == DateTime.MinValue) return 0;
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        // Map reader → object
        private static AppUser Map(SqlDataReader r)
        {
            return new AppUser
            {
                UserId = Convert.ToInt32(r["UserId"]),
                Name = r["Name"]?.ToString() ?? "",
                Email = r["Email"]?.ToString() ?? "",
                PasswordHash = r["PasswordHash"]?.ToString(),
                Role = r["Role"]?.ToString() ?? "Student",
                Gender = r["Gender"]?.ToString(),
                Designation = r["Designation"]?.ToString(),
                Department = r["Department"]?.ToString(),
                PhoneNumber = r["PhoneNumber"]?.ToString(),
                Address = r["Address"]?.ToString(),
                ProfilePicUrl = r["ProfilePicUrl"] == DBNull.Value ? null : r["ProfilePicUrl"]?.ToString(),
                DateOfBirth = r["DateOfBirth"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["DateOfBirth"]),
                IsActive = r["IsActive"] != DBNull.Value && Convert.ToBoolean(r["IsActive"])
            };
        }

        // ✅ Get all active users only
        public static List<AppUser> GetAll()
        {
            var list = new List<AppUser>();
            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var sql = "SELECT * FROM Users WHERE IsActive = 1 ORDER BY UserId DESC";
                using (var cmd = new SqlCommand(sql, con))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(Map(r));
                }
            }
            return list;
        }

        public static AppUser? GetById(int id)
        {
            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var sql = "SELECT * FROM Users WHERE UserId = @Id AND IsActive = 1";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read()) return Map(r);
                }
            }
            return null;
        }

        public static AppUser? GetByEmail(string email)
        {
            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var sql = "SELECT * FROM Users WHERE Email = @Email AND IsActive = 1";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read()) return Map(r);
                }
            }
            return null;
        }

        // ✅ Create
        public static int Create(AppUser u)
        {
            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var sql = @"
INSERT INTO Users
(Name, Email, PasswordHash, Role, Gender, Designation, Department, PhoneNumber, Address, DateOfBirth, IsActive, ProfilePicUrl)
OUTPUT INSERTED.UserId
VALUES
(@Name,@Email,@PasswordHash,@Role,@Gender,@Designation,@Department,@PhoneNumber,@Address,@DateOfBirth,@IsActive,@ProfilePicUrl)";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Name", u.Name ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", u.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@PasswordHash", u.PasswordHash ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Role", u.Role ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Gender", u.Gender ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Designation", u.Designation ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Department", u.Department ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", u.PhoneNumber ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", u.Address ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DateOfBirth", u.DateOfBirth == DateTime.MinValue ? (object)DBNull.Value : u.DateOfBirth);
                    cmd.Parameters.AddWithValue("@IsActive", true);
                    cmd.Parameters.AddWithValue("@ProfilePicUrl", u.ProfilePicUrl ?? (object)DBNull.Value);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // ✅ Update (with optional password)
        public static bool Update(int id, AppUser u, bool updatePassword)
        {
            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var sb = new System.Text.StringBuilder();
                sb.Append("UPDATE Users SET Name=@Name, Email=@Email, Role=@Role, Gender=@Gender, ");
                sb.Append("Designation=@Designation, Department=@Department, PhoneNumber=@PhoneNumber, Address=@Address, ");
                sb.Append("DateOfBirth=@DateOfBirth, ProfilePicUrl=@ProfilePicUrl, IsActive=@IsActive");

                if (updatePassword)
                    sb.Append(", PasswordHash=@PasswordHash");

                sb.Append(" WHERE UserId=@UserId");

                using (var cmd = new SqlCommand(sb.ToString(), con))
                {
                    cmd.Parameters.AddWithValue("@Name", u.Name ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", u.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Role", u.Role ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Gender", u.Gender ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Designation", u.Designation ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Department", u.Department ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", u.PhoneNumber ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", u.Address ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DateOfBirth", u.DateOfBirth == DateTime.MinValue ? (object)DBNull.Value : u.DateOfBirth);
                    cmd.Parameters.AddWithValue("@IsActive", u.IsActive);
                    cmd.Parameters.AddWithValue("@ProfilePicUrl", u.ProfilePicUrl ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserId", id);

                    if (updatePassword)
                        cmd.Parameters.AddWithValue("@PasswordHash", u.PasswordHash ?? (object)DBNull.Value);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ✅ Soft delete instead of hard delete
        public static bool Delete(int id)
        {
            using (var con = DatabaseHelper.GetConnection())
            {
                con.Open();
                var sql = "UPDATE Users SET IsActive = 0 WHERE UserId=@Id";
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
