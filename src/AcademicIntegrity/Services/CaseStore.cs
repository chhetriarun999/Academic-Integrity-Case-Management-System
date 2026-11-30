using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace AcademicIntegrity
{
    // Local educational-demo storage. Not a secure institutional records system.
    internal static class CaseStore
    {
        internal const string Header = "StudentName\tStudentNumber\tStudentEmail\tFacultyName1\tFormDate1\tCourse\tAssignment\tFacultyName2\tTerm\tViolation\tCheck1\tCheck2\tFacultySignature\tFacultyName3\tFormDate2";
        internal static string MasterPath()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Academic Integrity Demo", DateTime.Now.Year.ToString());
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, "cases.tsv");
            if (!File.Exists(path)) File.WriteAllLines(path, new[] { Header });
            return path;
        }
        internal static bool ValidRow(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return false;
            string[] parts = line.Split('\t');
            return parts.Length == 15 && !string.IsNullOrWhiteSpace(parts[1]);
        }
        internal static string Find(string path, string number)
        {
            return File.ReadLines(path).Skip(1).FirstOrDefault(line => ValidRow(line) && string.Equals(line.Split('\t')[1], number, StringComparison.OrdinalIgnoreCase));
        }
        internal static void Save(string path, string line, string originalNumber, bool edit)
        {
            if (!ValidRow(line)) throw new InvalidOperationException("Enter a student number before saving.");
            var lines = File.ReadAllLines(path).ToList();
            string number = line.Split('\t')[1];
            int index = lines.FindIndex(1, item => ValidRow(item) && string.Equals(item.Split('\t')[1], edit ? originalNumber : number, StringComparison.OrdinalIgnoreCase));
            if (edit)
            {
                if (index < 0) throw new InvalidOperationException("The selected record no longer exists.");
                if (!string.Equals(number, originalNumber, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Student number cannot be changed while editing an existing case.");
                lines[index] = line;
            }
            else
            {
                if (index >= 0) throw new InvalidOperationException("A record already exists for that student number. Use Edit instead.");
                lines.Add(line);
            }
            WriteAtomic(path, lines);
        }
        internal static int Delete(string path, string number)
        {
            var lines = File.ReadAllLines(path).ToList();
            int removed = 0;
            for (int i = lines.Count - 1; i >= 1; i--)
            {
                if (ValidRow(lines[i]) && string.Equals(lines[i].Split('\t')[1], number, StringComparison.OrdinalIgnoreCase))
                { lines.RemoveAt(i); removed++; }
            }
            if (removed == 0) return 0;
            WriteAtomic(path, lines);
            string folder = CaseDirectory(path, number);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            return removed;
        }
        internal static int Count(string path) => File.ReadLines(path).Skip(1).Count(ValidRow);
        private static string CaseDirectory(string master, string number)
        {
            using (var sha = SHA256.Create())
            {
                string key = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(number.Trim().ToUpperInvariant()))).Replace("-", "");
                return Path.Combine(Path.GetDirectoryName(master), "case-sections", key);
            }
        }
        internal static string Section(string master, string number, string section)
        {
            if (string.IsNullOrEmpty(master) || string.IsNullOrWhiteSpace(number) || Find(master, number) == null)
                throw new InvalidOperationException("Open or save a case first.");
            string folder = CaseDirectory(master, number);
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, section + ".txt");
        }
        private static void WriteAtomic(string path, IEnumerable<string> lines)
        {
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllLines(temp, lines);
                if (File.Exists(path)) File.Replace(temp, path, null); else File.Move(temp, path);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
        internal static string CleanField(string value) => (value ?? "").Replace("\r", "").Replace("\n", " ").Replace("\t", " ");
    }
}
