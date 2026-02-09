using ContactManager.DTOs;
using ContactManager.Interfaces;
using ContactManager.Models;
using System.Globalization;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ContactManager.Services
{
    public class CsvMapper : ICsvMapper
    {
        public bool TryMap(CsvRow row, out Contact contact, out string error)
        {
            contact = default!;
            error = "";
            if (!ValidateName(row.Name, out var name, out error))
                return false;

            if (!ValidatePhone(row.Phone, out var phone, out error))
                return false;

            if (!TryParseDateOnly(row.DateOfBirth, out var dob, out error))
                return false;

            if (!TryParseBool(row.Married, out var married, out error))
                return false;

            if (!TryParseSalary(row.Salary, out var salary, out error))
                return false;

            contact = new Contact
            {
                Id = Guid.NewGuid(),
                Name = name,
                DateOfBirth = dob,
                Married = married,
                Phone = phone,
                Salary = salary
            };
            return true;

        }

        private bool ValidateName(string input, out string name, out string error)
        {
            name = (input ?? "").Trim();
            error = "";

            if (name.Length == 0)
            {
                error = "Name is required.";
                return false;
            }
            if (name.Length > 14)
            {
                error = "Name is too long (max 14).";
                return false;
            }

            return true;
        }

        private bool ValidatePhone(string input, out string phone, out string error)
        {
            phone = (input ?? "").Trim();
            error = "";

            if (phone.Length == 0)
            {
                error = "Phone is required.";
                return false;
            }
            if (phone.Length > 10)
            {
                error = "Phone is too long (max 10).";
                return false;
            }

            if (!phone.All(char.IsDigit)) { error = "Phone must contain digits only."; return false; }

            return true;
        }

        private bool TryParseDateOnly(string input, out DateOnly dob, out string error)
        {
            input = (input ?? "").Trim();
            error = "";

            var formats = new[] { "yyyy-MM-dd", "dd.MM.yyyy" };
            foreach (var f in formats)
            {
                if (DateOnly.TryParseExact(input, f, CultureInfo.InvariantCulture, DateTimeStyles.None, out dob))
                    return true;
            }

            dob = default;
            error = "DateOfBirth has invalid format. Use yyyy-MM-dd or dd.MM.yyyy.";
            return false;
        }

        private bool TryParseBool(string input, out bool value, out string error)
        {
            input = (input ?? "").Trim().ToLowerInvariant();
            error = "";

            if (bool.TryParse(input, out value))
                return true;

            if (input is "1" or "yes" or "y") { value = true; return true; }
            if (input is "0" or "no" or "n") { value = false; return true; }

            value = false;
            error = "Married has invalid format. Use true/false or 1/0.";
            return false;
        }

        private static bool TryParseSalary(string input, out decimal salary, out string error)
        {
            input = (input ?? "").Trim();
            error = "";

            if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out salary))
            {
                error = "Salary has invalid format. Use dot as decimal separator (e.g. 1234.56).";
                return false;
            }

            if (salary < 0)
            {
                error = "Salary must be >= 0.";
                return false;
            }

            return true;
        }
    }
}
