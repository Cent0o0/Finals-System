using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    internal static class CertificateDocumentStorage
    {
        // SAVE SUPPORTING DOCUMENTS
        internal static void SaveSupportingDocuments(SqlConnection connection,
            SqlTransaction transaction, int requestID, List<string> selectedFiles)
        {
            string query = @"
                INSERT INTO dbo.CertificateSupportingDocuments
                (RequestID, FileName, FileData)
                VALUES (@RequestID, @FileName, @FileData)";

            foreach (string file in selectedFiles)
            {
                FileInfo fileInfo = new FileInfo(file);

                if (fileInfo.Length > 5 * 1024 * 1024)
                {
                    throw new Exception("Each file must not exceed 5 MB.");
                }

                string fileName = Path.GetFileName(file);
                byte[] fileData = File.ReadAllBytes(file);

                if (fileData.Length > 5 * 1024 * 1024)
                {
                    throw new Exception("Each file must not exceed 5 MB.");
                }

                using (SqlCommand command = new SqlCommand(
                    query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@RequestID", requestID);
                    command.Parameters.AddWithValue("@FileName", fileName);

                    command.Parameters.Add("@FileData",
                        SqlDbType.VarBinary, -1).Value = fileData;

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
