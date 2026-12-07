using System;
using System.Collections.Generic;
using System.Text;

namespace Barangay_E_Service_System.DATA
{

    namespace Barangay_E_Service_System.DATA
    {
        public enum UserRole
        {
            Admin,Resident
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

}
