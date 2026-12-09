using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    internal static class CertificateRequestLimit
    {
        internal static DateTime? GetSubmissionTime(SqlConnection connection, SqlTransaction transaction,
            int residentID, string certificateType)
        {
            // Hold the resident's update lock until the submission commits or rolls back.
            // This also serializes submissions when no previous certificate request exists.
            const string query = @"
                IF NOT EXISTS
                (
                    SELECT 1 FROM dbo.Residents WITH (UPDLOCK, HOLDLOCK)
                    WHERE ResidentID = @ResidentID
                )
                    THROW 50001, 'Resident profile could not be found.', 1;

                -- Philippine Standard Time is UTC+8. Read the clock after taking the lock.
                DECLARE @DateRequested datetime2(7) = DATEADD(HOUR, 8, SYSUTCDATETIME());
                DECLARE @DayStart date = CONVERT(date, @DateRequested);
                DECLARE @NextDay date = DATEADD(DAY, 1, @DayStart);

                SELECT CASE WHEN EXISTS
                (
                    SELECT 1 FROM dbo.CertificateRequests
                    WHERE ResidentID = @ResidentID
                    AND CertificateType = @CertificateType
                    AND DateRequested >= @DayStart
                    AND DateRequested < @NextDay
                )
                THEN NULL ELSE @DateRequested END;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@ResidentID", SqlDbType.Int).Value = residentID;
                command.Parameters.Add("@CertificateType", SqlDbType.NVarChar, 100).Value = certificateType;
                return command.ExecuteScalar() as DateTime?;
            }
        }

        internal static void ShowLimitWarning(IWin32Window owner, string certificateType)
        {
            MessageBox.Show(owner,
                "You already submitted a request for " + certificateType +
                " today. You can request it again after midnight Philippine time.",
                "Daily Certificate Request Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
