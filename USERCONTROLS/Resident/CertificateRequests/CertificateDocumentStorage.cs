using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    internal static class CertificateDocumentStorage
    {
        private const int MaxFileSize = 5 * 1024 * 1024;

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

                if (fileInfo.Length > MaxFileSize)
                {
                    throw new Exception("Each file must not exceed 5 MB.");
                }

                string fileName = Path.GetFileName(file);
                byte[] fileData = File.ReadAllBytes(file);

                if (fileData.Length > MaxFileSize)
                {
                    throw new Exception("Each file must not exceed 5 MB.");
                }

                SaveDocument(connection, transaction, query, requestID, fileName, fileData);
            }
        }

        internal static void SaveComplaintEvidence(SqlConnection connection,
            SqlTransaction transaction, int complaintID, List<string> selectedFiles)
        {
            string query = @"
                INSERT INTO dbo.ComplaintEvidence
                (ComplaintID, FileName, FileData)
                VALUES (@RequestID, @FileName, @FileData)";

            foreach (string file in selectedFiles)
            {
                byte[] fileData = ReadEvidenceFile(file);
                SaveDocument(connection, transaction, query, complaintID, Path.GetFileName(file), fileData);
            }
        }

        private static void SaveDocument(SqlConnection connection, SqlTransaction transaction,
            string query, int requestID, string fileName, byte[] fileData)
        {
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@RequestID", requestID);
                command.Parameters.AddWithValue("@FileName", fileName);
                command.Parameters.Add("@FileData", SqlDbType.VarBinary, -1).Value = fileData;
                command.ExecuteNonQuery();
            }
        }

        internal static byte[] ReadEvidenceFile(string file)
        {
            string fileName = Path.GetFileName(file);
            string extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (fileName.Length > 255)
            {
                throw new IOException("The filename must be 255 characters or fewer.");
            }

            // Check the file header as well as the extension.
            ReadOnlySpan<byte> signature = extension switch
            {
                ".jpg" or ".jpeg" => new byte[] { 0xFF, 0xD8, 0xFF },
                ".png" => new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A },
                ".pdf" => "%PDF-"u8,
                _ => throw new IOException("Evidence must be a JPG, JPEG, PNG, or PDF file.")
            };

            using (FileStream stream = File.OpenRead(file))
            {
                long fileSize = stream.Length;
                if (fileSize > MaxFileSize)
                {
                    throw new IOException("Each file must not exceed 5 MB.");
                }

                byte[] fileData = new byte[(int)fileSize];
                stream.ReadExactly(fileData);
                if (!fileData.AsSpan().StartsWith(signature))
                {
                    throw new IOException("The file contents do not match its extension.");
                }

                return fileData;
            }
        }
    }
}
