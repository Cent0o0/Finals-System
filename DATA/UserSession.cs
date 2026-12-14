using System;
using System.Collections.Generic;
using System.Text;

namespace Barangay_E_Service_System.DATA
{
    public enum UserRole
    {
        Admin,
        Resident
    }

    public static class UserSession
    {
        public static int UserID { get; private set; }
        public static int? ResidentID { get; private set; }
        public static string Email { get; private set; } = "";
        public static string FullName { get; private set; } = "";
        public static UserRole? Role { get; private set; }

        public static bool IsAuthenticated
        {
            get { return Role.HasValue; }
        }

        public static void SetSession(int userID, int? residentID, string email, string fullName, UserRole role)
        {
            UserID = userID;
            ResidentID = residentID;
            Email = email;
            FullName = fullName;
            Role = role;
        }

        internal static bool CheckActiveResident(Control screen, Microsoft.Data.SqlClient.SqlConnection connection,
            int residentID, Microsoft.Data.SqlClient.SqlTransaction? transaction = null)
        {
            // Keep the account active until the pending write commits or rolls back.
            const string query = @"SELECT 1 FROM dbo.Users u WITH (HOLDLOCK)
                INNER JOIN dbo.Residents r ON r.UserID = u.UserID
                WHERE u.UserID = @UserID AND r.ResidentID = @ResidentID
                  AND u.Role = 'resident' AND u.IsActive = 1";
            using var command = new Microsoft.Data.SqlClient.SqlCommand(query, connection, transaction);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@ResidentID", residentID);
            if (Role == UserRole.Resident && ResidentID == residentID && command.ExecuteScalar() != null)
                return true;

            transaction?.Rollback();
            ClearSession();
            if (screen.FindForm() is MainForm main)
            {
                main.ShowResidentLoginControl();
                MessageBox.Show(main, "Your resident session has ended. Please contact the barangay administrator if your account was deactivated.");
            }
            return false;
        }

        public static void ClearSession()
        {
            UserID = 0;
            ResidentID = null;
            Email = "";
            FullName = "";
            Role = null;
        }
    }
}
