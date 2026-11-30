using System;

namespace AcademicIntegrity
{
    public enum DemoRole { Faculty, Student, Chair, Dean }
    public enum CasePage { Report, StudentReview, FacultyReview, ChairReview, DeanReview, FacultyComments, StudentComments }
    public sealed class Review
    {
        public string Decision { get; set; } = "";
        public string Explanation { get; set; } = "";
        public string Comments { get; set; } = "";
        public string Name { get; set; } = "";
        public string Signature { get; set; } = "";
        public string Email { get; set; } = "";
        public string Date { get; set; } = "";
        public bool Submitted { get; set; }
    }
    public sealed class CaseRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string StudentNumber { get; set; } = "";
        public string StudentName { get; set; } = "";
        public string StudentEmail { get; set; } = "";
        public string FacultyName { get; set; } = "";
        public string Course { get; set; } = "";
        public string Department { get; set; } = "";
        public string Term { get; set; } = "";
        public string Assignment { get; set; } = "";
        public string ReportDate { get; set; } = "";
        public string Description { get; set; } = "";
        public string Sanction { get; set; } = "";
        public string Evidence { get; set; } = "";
        public bool SupportPersonAdvised { get; set; }
        public bool WrittenStatementAdvised { get; set; }
        public string FacultySignature { get; set; } = "";
        public string FacultySignedName { get; set; } = "";
        public string FacultySignedDate { get; set; } = "";
        public string ReleasedDate { get; set; } = "";
        public string FacultyComments { get; set; } = "";
        public string StudentComments { get; set; } = "";
        public Review StudentReview { get; set; } = new Review();
        public Review FacultyReview { get; set; } = new Review();
        public Review ChairReview { get; set; } = new Review();
        public Review DeanReview { get; set; } = new Review();
        public int Revision { get; set; }
        public string UpdatedUtc { get; set; } = "";
        public string DisplayId { get { return "AI-" + Id.Substring(0, 8).ToUpperInvariant(); } }
        public string Status { get { return DeanReview.Submitted ? "Dean review complete" : ChairReview.Submitted ? "Awaiting dean" : FacultyReview.Submitted ? "Awaiting chair" : StudentReview.Submitted ? "Awaiting faculty" : !string.IsNullOrEmpty(ReleasedDate) ? "Awaiting student" : "Draft"; } }
    }
}
