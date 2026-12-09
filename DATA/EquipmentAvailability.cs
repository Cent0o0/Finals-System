using System.Data;

namespace Barangay_E_Service_System.DATA
{
    internal static class EquipmentAvailability
    {
        internal static int GetAvailableQuantity(DataTable reservations, int equipmentID, int usableQuantity,
            DateTime borrowingDate, DateTime returnDate, DateTime today)
        {
            if (usableQuantity <= 0 || returnDate < borrowingDate)
                return 0;

            int firstDay = DateOnly.FromDateTime(borrowingDate).DayNumber;
            int lastDay = DateOnly.FromDateTime(returnDate).DayNumber;
            var changes = new SortedDictionary<int, long>();

            // Count only the dates when stock usage changes.
            foreach (DataRow reservation in reservations.Rows)
            {
                if (reservation["EquipmentID"] is not int itemID || itemID != equipmentID ||
                    reservation["Quantity"] is not int quantity || quantity <= 0 ||
                    reservation["EventDate"] is not DateTime start)
                    continue;

                DateTime end = reservation["ReturnDate"] is DateTime storedReturn ? storedReturn.Date : start.Date;
                if (string.Equals(Convert.ToString(reservation["Status"]), "Borrowed", StringComparison.Ordinal) &&
                    end < today.Date)
                    end = returnDate.Date;

                int from = Math.Max(firstDay, DateOnly.FromDateTime(start).DayNumber);
                int to = Math.Min(lastDay, DateOnly.FromDateTime(end).DayNumber);
                if (from > to)
                    continue;

                changes[from] = changes.GetValueOrDefault(from) + quantity;
                changes[to + 1] = changes.GetValueOrDefault(to + 1) - quantity;
            }

            long reserved = 0;
            long peak = 0;
            foreach (long quantityChange in changes.Values)
            {
                reserved += quantityChange;
                peak = Math.Max(peak, reserved);
            }

            return (int)Math.Max(0, usableQuantity - peak);
        }
    }
}

