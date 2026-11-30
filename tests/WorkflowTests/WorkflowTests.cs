using System;
using System.IO;
using AcademicIntegrity;

internal static class WorkflowTests
{
    private static int count;
    private static void Check(bool condition,string message){if(!condition)throw new Exception(message);count++;Console.WriteLine("PASS: "+message);}
    private static void Denied(Action action,string message){try{action();}catch(InvalidOperationException){Check(true,message);return;}throw new Exception("Expected denial: "+message);}
    private static CaseRecord Sample(string student)
    {
        string today=DateTime.Today.ToString("yyyy-MM-dd");
        return new CaseRecord{StudentNumber=student,StudentName="Fictional Student",StudentEmail="student@example.invalid",FacultyName="Demo Faculty",Course="COMP DEMO",Department="Computing",Term="Demo term",Assignment="Assignment 1",ReportDate=today,Description="Fictional example",Evidence="Example evidence reference",FacultySignature="Demo",FacultySignedName="Demo Faculty",FacultySignedDate=today,SupportPersonAdvised=true,WrittenStatementAdvised=true};
    }
    private static Review Sign(string decision="Yes"){return new Review{Name="Demo",Signature="Demo",Date=DateTime.Today.ToString("yyyy-MM-dd"),Decision=decision,Email="demo@example.invalid"};}
    public static int Main()
    {
        string dir=Path.Combine(Path.GetTempPath(),"academic-integrity-test-"+Guid.NewGuid().ToString("N"));
        try{
            var repo=new CaseRepository(dir);var faculty=DemoSession.Login("faculty","faculty");var student=DemoSession.Login("stu-DEMO-001","student");var other=DemoSession.Login("stu-DEMO-002","student");var chair=DemoSession.Login("chair","chair");var dean=DemoSession.Login("dean","dean");
            Check(DemoSession.Login("faculty","wrong")==null && DemoSession.Login("stu-real","student")==null,"Invalid demo login rejected");
            var draft=repo.Save(faculty,Sample("  demo-001  "),CasePage.Report,false);Check(draft.StudentNumber=="DEMO-001","Student number normalized on save");Check(repo.List(student).Count==0,"Unreleased draft hidden from student");
            var incomplete=repo.Get(faculty,draft.Id);incomplete.Evidence="";Denied(()=>repo.Save(faculty,incomplete,CasePage.Report,true),"Missing evidence prevents release");Check(repo.List(student).Count==0,"Failed release stays private");
            var notices=repo.Get(faculty,draft.Id);
            notices.SupportPersonAdvised=false;notices.WrittenStatementAdvised=false;
            notices=repo.Save(faculty,notices,CasePage.Report,false);
            Denied(()=>repo.Save(faculty,notices,CasePage.Report,true),"Unconfirmed notices prevent release");
            notices.SupportPersonAdvised=true;
            notices=repo.Save(faculty,notices,CasePage.Report,false);
            notices=new CaseRepository(dir).Get(faculty,notices.Id);
            Check(notices.SupportPersonAdvised && !notices.WrittenStatementAdvised,"Individual notice survives reopening");
            Denied(()=>repo.Save(faculty,notices,CasePage.Report,true),"One notice alone cannot release");
            notices.WrittenStatementAdvised=true;
            notices=repo.Save(faculty,notices,CasePage.Report,false);
            draft=new CaseRepository(dir).Get(faculty,notices.Id);
            Check(draft.SupportPersonAdvised && draft.WrittenStatementAdvised,"Both notices survive reopening the draft");
            Check(repo.List(student).Count==0,"Confirmed draft remains private until release");
            var c=repo.Save(faculty,draft,CasePage.Report,true);Check(new CaseRepository(dir).List(DemoSession.Login("  STU-demo-001  ","student")).Count==1,"Separate repository sees released case for matching account");var second=repo.Save(faculty,Sample("DEMO-001"),CasePage.Report,true);Check(c.Id!=second.Id && repo.List(student).Count==2,"Multiple independent cases for one student");Check(repo.List(other).Count==0,"Other student's case list isolated");Denied(()=>repo.Get(other,c.Id),"Direct cross-student access denied");
            Denied(()=>repo.Save(faculty,c,CasePage.StudentComments,false),"Faculty cannot write student comments");
            var own=repo.Get(student,c.Id);own.StudentComments="Private student statement\nSecond line";own=repo.Save(student,own,CasePage.StudentComments,false);Check(repo.Get(faculty,c.Id).StudentComments=="" && !CaseRepository.CanView(DemoRole.Faculty,CasePage.StudentComments),"Faculty cannot read student comments through application");Check(repo.Get(student,c.Id).StudentComments=="Private student statement\nSecond line" && repo.Get(student,second.Id).StudentComments=="","Comments persisted and isolated per case");
            Denied(()=>repo.Save(student,own,CasePage.Report,false),"Student cannot edit faculty report");Denied(()=>repo.Save(faculty,c,CasePage.FacultyComments,false),"Stale record cannot overwrite changes");
            var f=repo.Get(faculty,c.Id);f.FacultyReview=Sign();Denied(()=>repo.Save(faculty,f,CasePage.FacultyReview,true),"Faculty cannot bypass seven-day response period");
            own.StudentReview=Sign();own=repo.Save(student,own,CasePage.StudentReview,true);Denied(()=>repo.Save(student,own,CasePage.StudentReview,false),"Submitted response locked");
            Check(repo.List(chair).Count==0,"Chair cannot access before faculty follow-up");f=repo.Get(faculty,c.Id);f.FacultyReview=Sign();f=repo.Save(faculty,f,CasePage.FacultyReview,true);Check(repo.List(chair).Count==1 && repo.List(dean).Count==0,"Routing to chair before dean");
            var a=repo.Get(chair,c.Id);a.ChairReview=Sign("No");Denied(()=>repo.Save(chair,a,CasePage.ChairReview,true),"No decision requires explanation");a.ChairReview.Explanation="Demo reason";a=repo.Save(chair,a,CasePage.ChairReview,true);var d=repo.Get(dean,c.Id);d.DeanReview=Sign();d=repo.Save(dean,d,CasePage.DeanReview,true);Check(d.Status=="Dean review complete","All five steps complete");
            Check(new CaseRepository(dir).Get(student,c.Id).StudentComments=="Private student statement\nSecond line","Records survive repository restart");
            var disposable=repo.Save(faculty,Sample("DEMO-003"),CasePage.Report,false);Denied(()=>repo.DeleteDraft(student,disposable.Id),"Student cannot delete drafts");Denied(()=>repo.DeleteDraft(faculty,c.Id),"Released cases protected from deletion");repo.DeleteDraft(faculty,disposable.Id);Check(repo.List(faculty).Count==2,"Faculty can delete selected draft only");
            Console.WriteLine(count+" checks passed.");return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}
    }
}
