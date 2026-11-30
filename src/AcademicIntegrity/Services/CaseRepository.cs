using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace AcademicIntegrity
{
    public sealed class DemoSession
    {
        public DemoRole Role { get; private set; }
        public string StudentNumber { get; private set; }
        private DemoSession(DemoRole role, string number = "") { Role = role; StudentNumber = number; }
        public static string NormalizeStudentNumber(string number) { return (number ?? "").Trim().ToUpperInvariant(); }
        public static bool IsDemoNumber(string number) { return Regex.IsMatch(NormalizeStudentNumber(number), @"\ADEMO-[0-9]{3,8}\z", RegexOptions.CultureInvariant); }
        public static bool SameStudent(string left, string right) { return IsDemoNumber(left) && IsDemoNumber(right) && string.Equals(NormalizeStudentNumber(left), NormalizeStudentNumber(right), StringComparison.Ordinal); }
        public static DemoSession Login(string username, string password)
        {
            string user = (username ?? "").Trim().ToLowerInvariant();
            if (user == "faculty" && password == "faculty") return new DemoSession(DemoRole.Faculty);
            if ((user == "chair" && password == "chair") || (user == "department" && password == "department")) return new DemoSession(DemoRole.Chair);
            if (user == "dean" && password == "dean") return new DemoSession(DemoRole.Dean);
            if (user.StartsWith("stu-") && password == "student" && IsDemoNumber(user.Substring(4))) return new DemoSession(DemoRole.Student, NormalizeStudentNumber(user.Substring(4)));
            return null;
        }
    }
    public sealed class CaseRepository
    {
        private readonly string folder;
        private readonly XmlSerializer serializer = new XmlSerializer(typeof(CaseRecord));
        public CaseRepository(string storage = null) { folder = storage ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AcademicIntegrityDemo", "Cases-v2"); }
        private string PathFor(string id) { Guid key; if (!Guid.TryParseExact(id, "N", out key)) throw new InvalidOperationException("Invalid case ID."); return Path.Combine(folder, key.ToString("N") + ".xml"); }
        private CaseRecord Read(string path)
        {
            using (var stream = File.OpenRead(path)) using (var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null })) return (CaseRecord)serializer.Deserialize(reader);
        }
        private static bool Released(CaseRecord c) { return !string.IsNullOrEmpty(c.ReleasedDate); }
        private static bool Visible(DemoSession s, CaseRecord c)
        {
            if (s == null) return false;
            if (s.Role == DemoRole.Faculty) return true;
            if (s.Role == DemoRole.Student) return Released(c) && DemoSession.SameStudent(s.StudentNumber,c.StudentNumber);
            if (s.Role == DemoRole.Chair) return c.FacultyReview.Submitted;
            return s.Role == DemoRole.Dean && c.ChairReview.Submitted;
        }
        public List<CaseRecord> List(DemoSession s)
        {
            Directory.CreateDirectory(folder);
            return Directory.GetFiles(folder, "*.xml").Select(Read).Where(c => Visible(s,c)).OrderByDescending(c => c.UpdatedUtc).Select(c => Redact(s,c)).ToList();
        }
        public CaseRecord Get(DemoSession s, string id)
        {
            var c = Read(PathFor(id)); if (!Visible(s,c)) throw new InvalidOperationException("This case is not available to your demo account."); return Redact(s,c);
        }
        private static CaseRecord Redact(DemoSession s, CaseRecord c)
        {
            // Faculty cannot access private student remarks through the application.
            if (s.Role == DemoRole.Faculty) c.StudentComments = "";
            if (s.Role == DemoRole.Student) { c.FacultyReview = new Review { Submitted = c.FacultyReview.Submitted }; c.ChairReview = new Review { Submitted = c.ChairReview.Submitted }; c.DeanReview = new Review { Submitted = c.DeanReview.Submitted }; }
            return c;
        }
        public static bool CanView(DemoRole role, CasePage page)
        {
            if (role == DemoRole.Student) return page == CasePage.Report || page == CasePage.StudentReview || page == CasePage.FacultyComments || page == CasePage.StudentComments;
            if (role == DemoRole.Faculty) return page != CasePage.StudentComments;
            return true;
        }
        public static bool CanEdit(DemoSession s, CaseRecord c, CasePage p)
        {
            if (s == null || c == null) return false;
            switch (p)
            {
                case CasePage.Report: return s.Role == DemoRole.Faculty && !Released(c);
                case CasePage.StudentReview: return s.Role == DemoRole.Student && Released(c) && DemoSession.SameStudent(s.StudentNumber,c.StudentNumber) && !c.StudentReview.Submitted && !c.FacultyReview.Submitted;
                case CasePage.FacultyReview: return s.Role == DemoRole.Faculty && Released(c) && !c.FacultyReview.Submitted;
                case CasePage.ChairReview: return s.Role == DemoRole.Chair && c.FacultyReview.Submitted && !c.ChairReview.Submitted;
                case CasePage.DeanReview: return s.Role == DemoRole.Dean && c.ChairReview.Submitted && !c.DeanReview.Submitted;
                case CasePage.FacultyComments: return s.Role == DemoRole.Faculty && c.Revision > 0 && !c.FacultyReview.Submitted;
                case CasePage.StudentComments: return s.Role == DemoRole.Student && Released(c) && DemoSession.SameStudent(s.StudentNumber,c.StudentNumber) && !c.DeanReview.Submitted;
                default: return false;
            }
        }
        private static void Required(params string[] values) { if (values.Any(string.IsNullOrWhiteSpace)) throw new InvalidOperationException("Complete all required fields before submitting."); }
        private static void ValidDate(string value) { DateTime d; if (!DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) throw new InvalidOperationException("Use dates in YYYY-MM-DD format."); }
        private static void ValidateReport(CaseRecord c, bool submit)
        {
            Required(c.StudentName,c.StudentNumber,c.Course);
            if (!DemoSession.IsDemoNumber(c.StudentNumber)) throw new InvalidOperationException("Use a fictional student number, e.g. DEMO-001.");
            c.StudentNumber = DemoSession.NormalizeStudentNumber(c.StudentNumber);
            if (submit)
            {
                var required = new Dictionary<string,string> {
                    {"Student email",c.StudentEmail}, {"Faculty member name",c.FacultyName},
                    {"Department",c.Department}, {"Term or semester",c.Term}, {"Assignment or exam",c.Assignment},
                    {"Description",c.Description}, {"Evidence reference",c.Evidence}, {"Faculty typed signature",c.FacultySignature},
                    {"Faculty signed name",c.FacultySignedName}, {"Date signed",c.FacultySignedDate}, {"Report date",c.ReportDate}
                };
                var missing = required.Where(x => string.IsNullOrWhiteSpace(x.Value)).Select(x => x.Key).ToList();
                if (!c.SupportPersonAdvised) missing.Add("Support person notice");
                if (!c.WrittenStatementAdvised) missing.Add("Written statement notice");
                if (missing.Count > 0) throw new InvalidOperationException("Cannot release yet. Complete these fields:\n- " + string.Join("\n- ", missing));
                ValidDate(c.ReportDate); ValidDate(c.FacultySignedDate);
            }
        }
        private static void CopyReport(CaseRecord c, CaseRecord input)
        {
            c.StudentNumber=input.StudentNumber; c.StudentName=input.StudentName; c.StudentEmail=input.StudentEmail; c.FacultyName=input.FacultyName; c.Course=input.Course; c.Department=input.Department; c.Term=input.Term; c.Assignment=input.Assignment; c.ReportDate=input.ReportDate; c.Description=input.Description; c.Sanction=input.Sanction; c.Evidence=input.Evidence; c.SupportPersonAdvised=input.SupportPersonAdvised; c.WrittenStatementAdvised=input.WrittenStatementAdvised; c.FacultySignature=input.FacultySignature; c.FacultySignedName=input.FacultySignedName; c.FacultySignedDate=input.FacultySignedDate;
        }
        private static void ValidateReview(Review r, CasePage p)
        {
            Required(r.Name,r.Signature,r.Date); ValidDate(r.Date);
            if (p == CasePage.StudentReview) Required(r.Email);
            if (p != CasePage.FacultyReview && r.Decision != "Yes" && r.Decision != "No") throw new InvalidOperationException("Select Yes or No.");
            if ((p == CasePage.ChairReview || p == CasePage.DeanReview) && r.Decision == "No") Required(r.Explanation);
        }
        public void DeleteDraft(DemoSession s, string id)
        {
            if(s == null || s.Role != DemoRole.Faculty) throw new InvalidOperationException("Only faculty can delete draft cases.");
            string path=PathFor(id); var c=Read(path);
            if(Released(c)) throw new InvalidOperationException("Released cases cannot be deleted in this demo.");
            File.Delete(path);
        }
        public CaseRecord Save(DemoSession s, CaseRecord input, CasePage p, bool submit)
        {
            // Reload the stored case and copy only the fields owned by the current role.
            // A stale window cannot silently overwrite another saved revision.
            Directory.CreateDirectory(folder); string path=PathFor(input.Id);
            CaseRecord c = File.Exists(path) ? Read(path) : new CaseRecord { Id=input.Id };
            if (c.Revision != input.Revision) throw new InvalidOperationException("Case changed since you opened it. Return to the dashboard and reopen it.");
            if (c.Revision > 0 && !Visible(s,c)) throw new InvalidOperationException("Case access denied.");
            if (!CanEdit(s,c,p)) throw new InvalidOperationException("This section is read-only for your role or workflow stage.");
            switch(p)
            {
                case CasePage.Report:
                    CopyReport(c,input); ValidateReport(c,submit); if(submit) c.ReleasedDate=DateTime.Today.ToString("yyyy-MM-dd"); break;
                case CasePage.StudentReview:
                    c.StudentReview=input.StudentReview; if(submit) ValidateReview(c.StudentReview,p); c.StudentReview.Submitted=submit; break;
                case CasePage.FacultyReview:
                    if (submit && !c.StudentReview.Submitted && DateTime.Today < DateTime.ParseExact(c.ReleasedDate,"yyyy-MM-dd",CultureInfo.InvariantCulture).AddDays(7)) throw new InvalidOperationException("Wait for the student response or seven days after release.");
                    if(submit && !c.StudentReview.Submitted && string.IsNullOrWhiteSpace(input.FacultyReview.Comments)) throw new InvalidOperationException("Document the missing student response before proceeding.");
                    c.FacultyReview=input.FacultyReview; if(submit) ValidateReview(c.FacultyReview,p); c.FacultyReview.Submitted=submit; break;
                case CasePage.ChairReview:
                    c.ChairReview=input.ChairReview; if(submit) ValidateReview(c.ChairReview,p); c.ChairReview.Submitted=submit; break;
                case CasePage.DeanReview:
                    c.DeanReview=input.DeanReview; if(submit) ValidateReview(c.DeanReview,p); c.DeanReview.Submitted=submit; break;
                case CasePage.FacultyComments: c.FacultyComments=input.FacultyComments; break;
                case CasePage.StudentComments: c.StudentComments=input.StudentComments; break;
            }
            c.Revision++; c.UpdatedUtc=DateTime.UtcNow.ToString("o",CultureInfo.InvariantCulture);
            string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try { using(var stream=File.Create(temp)) serializer.Serialize(stream,c); if(File.Exists(path)) File.Replace(temp,path,null); else File.Move(temp,path); } finally { if(File.Exists(temp)) File.Delete(temp); }
            return Redact(s,c);
        }
    }
}
