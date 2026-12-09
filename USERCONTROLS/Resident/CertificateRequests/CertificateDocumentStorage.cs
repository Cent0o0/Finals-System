using Barangay_E_Service_System.DATA;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    internal static class CertificateDocumentStorage
    {
        internal const int MaxEvidenceFiles = 10;

        // SAVE SUPPORTING DOCUMENTS
        internal static void SaveSupportingDocuments(SqlConnection connection,
            SqlTransaction transaction, int requestID, List<string> selectedFiles)
        {
            string query = @"
                INSERT INTO dbo.CertificateSupportingDocuments
                (RequestID, FileName, FileData)
                SELECT @RequestID, @FileName, @FileData
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM dbo.CertificateSupportingDocuments WITH (UPDLOCK, HOLDLOCK)
                    WHERE RequestID = @RequestID
                      AND (LOWER(FileName) = LOWER(@FileName) OR FileData = @FileData)
                )";

            foreach (string file in selectedFiles)
            {
                string fileName = Path.GetFileName(file);
                byte[] fileData = UploadValidation.ReadFile(file);

                SaveDocument(connection, transaction, query, requestID, fileName, fileData);
            }
        }

        internal static void SaveComplaintEvidence(SqlConnection connection,
            SqlTransaction transaction, int complaintID, List<string> selectedFiles)
        {
            string query = @"
                INSERT INTO dbo.ComplaintEvidence
                (ComplaintID, FileName, FileData)
                SELECT @RequestID, @FileName, @FileData
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM dbo.ComplaintEvidence WITH (UPDLOCK, HOLDLOCK)
                    WHERE ComplaintID = @RequestID
                      AND (LOWER(FileName) = LOWER(@FileName) OR FileData = @FileData)
                )";

            foreach (string file in selectedFiles)
            {
                byte[] fileData = UploadValidation.ReadFile(file);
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
                if (command.ExecuteNonQuery() != 1)
                    throw new IOException("An attachment with the same name or contents already exists.");
            }
        }

        internal static void SelectDocuments(IWin32Window owner, List<string> selectedFiles, ListBox documents,
            bool evidence = false)
        {
            using var dialog = new OpenFileDialog
            {
                Title = evidence ? "Attach Evidence" : "Attach Supporting Documents",
                Filter = "Supporting Files|*.pdf;*.jpg;*.jpeg;*.png",
                Multiselect = true
            };
            if (dialog.ShowDialog(owner) != DialogResult.OK)
                return;

            var names = new HashSet<string>(documents.Items.Cast<object>()
                .Select(item => item.ToString() ?? ""), StringComparer.OrdinalIgnoreCase);
            var contents = new HashSet<string>();
            foreach (string file in selectedFiles)
            {
                try
                {
                    contents.Add(Convert.ToHexString(SHA256.HashData(UploadValidation.ReadFile(file))));
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }

            foreach (string file in dialog.FileNames)
            {
                if (evidence && documents.Items.Count >= MaxEvidenceFiles)
                {
                    MessageBox.Show(owner, "You can attach up to 10 evidence files.");
                    return;
                }

                string name = Path.GetFileName(file);
                try
                {
                    string hash = Convert.ToHexString(SHA256.HashData(UploadValidation.ReadFile(file)));
                    if (names.Contains(name) || contents.Contains(hash))
                    {
                        MessageBox.Show(owner, "This attachment is already selected: " + name);
                        continue;
                    }
                    names.Add(name);
                    contents.Add(hash);
                    selectedFiles.Add(file);
                    documents.Items.Add(name);
                }
                catch (IOException)
                {
                    MessageBox.Show(owner, "Choose a readable, undamaged PDF, JPG, or PNG of 5 MB or less.\n" + name);
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show(owner, "The selected file could not be opened.\n" + name);
                }
            }
        }

        internal static bool ValidateDocuments(IWin32Window owner, IEnumerable<string> files)
        {
            var contents = new HashSet<string>();
            foreach (string file in files)
            {
                try
                {
                    string hash = Convert.ToHexString(SHA256.HashData(UploadValidation.ReadFile(file)));
                    if (contents.Add(hash))
                        continue;
                    MessageBox.Show(owner, "Remove the duplicate attachment: " + Path.GetFileName(file));
                    return false;
                }
                catch (IOException)
                {
                    MessageBox.Show(owner, "Replace the unreadable, damaged, or oversized attachment: " + Path.GetFileName(file));
                    return false;
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show(owner, "The selected file could not be opened: " + Path.GetFileName(file));
                    return false;
                }
            }
            return true;
        }
    }
}
