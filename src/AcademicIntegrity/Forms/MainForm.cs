using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AcademicIntegrity
{
    public sealed class MainForm : Form
    {
        private static readonly Color Teal=PortalTheme.ColorValue("primary"), Ink=PortalTheme.ColorValue("text"), Muted=PortalTheme.ColorValue("muted"), Canvas=PortalTheme.ColorValue("canvas"), Line=PortalTheme.ColorValue("border"), Accent=PortalTheme.ColorValue("accent"), Surface=PortalTheme.ColorValue("surface");
        private readonly CaseRepository repository=new CaseRepository();
        private DemoSession session;
        private CaseRecord current;
        private CasePage page;
        private bool dirty;
        private TableLayoutPanel shell, body, fields;
        private FlowLayoutPanel sidebar, footer;
        private Panel scroll;
        private Label identity, listHint, caseCounts;
        private readonly Dictionary<string,Control> inputs=new Dictionary<string,Control>();
        private List<CaseRecord> cases=new List<CaseRecord>();
        private DataGridView grid;
        private TextBox search;
        private static readonly CasePage[] Pages=(CasePage[])Enum.GetValues(typeof(CasePage));
        private static readonly string[] PageNames={"01  Case report","02  Student response","03  Faculty follow-up","04  Department chair","05  Dean review","06  Faculty comments","07  Student comments"};
        public MainForm()
        {
            Text="Academic Integrity | Case Management Demo"; StartPosition=FormStartPosition.CenterScreen;
            MinimumSize=new Size(850,620); Size=new Size(1200,800); WindowState=FormWindowState.Maximized;
            Font=PortalTheme.FontValue(); BackColor=Canvas; ForeColor=Ink; AutoScaleMode=AutoScaleMode.Dpi; DoubleBuffered=true;
            FormClosing+=(s,e)=>{ if(dirty && !Discard()) e.Cancel=true; }; ShowLogin();
        }
        private static Label LabelText(string text, float size=10, bool bold=false, Color? color=null)
        { return new Label { Text=text, AutoSize=true, Font=PortalTheme.FontValue(size,bold), ForeColor=color??Ink, Margin=new Padding(0,0,0,8), UseMnemonic=false }; }
        private static Button ButtonText(string text, Action action, bool primary=false)
        {
            var b=new Button { Text=text, AutoSize=true, AutoSizeMode=AutoSizeMode.GrowAndShrink,
                MinimumSize=new Size(104,44), Padding=new Padding(16,6,16,6), Margin=new Padding(0,0,8,8),
                FlatStyle=FlatStyle.Flat, BackColor=primary?Teal:Surface, ForeColor=primary?Surface:Teal,
                Font=PortalTheme.FontValue(10,true), Cursor=Cursors.Hand, UseVisualStyleBackColor=false };
            b.FlatAppearance.BorderSize=1; b.FlatAppearance.BorderColor=primary?Teal:Line;
            b.FlatAppearance.MouseOverBackColor=PortalTheme.ColorValue(primary?"primary-hover":"hover");
            b.FlatAppearance.MouseDownBackColor=PortalTheme.ColorValue(primary?"primary-pressed":"selection");
            b.Click+=(sender,e)=>action(); return b;
        }
        private static TableLayoutPanel Stack(int padding=0)
        { var p=new TableLayoutPanel {ColumnCount=1, RowCount=0, AutoSize=true, AutoSizeMode=AutoSizeMode.GrowAndShrink, Dock=DockStyle.Top, Padding=new Padding(padding), Margin=new Padding(0), BackColor=Surface}; p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); return p; }
        private static void Add(TableLayoutPanel parent,Control c)
        { int row=parent.RowCount++; parent.RowStyles.Add(new RowStyle(SizeType.AutoSize)); c.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top; parent.Controls.Add(c,0,row); if(c is Label || c is CheckBox){Action fit=()=>c.MaximumSize=new Size(Math.Max(160,parent.ClientSize.Width-parent.Padding.Horizontal-8),0);parent.SizeChanged+=(s,e)=>fit();fit();} }
        private static void Rule(TableLayoutPanel p){Add(p,new Panel {Height=1, BackColor=Line, Margin=new Padding(0,10,0,16)});}
        private static void Wrapped(TableLayoutPanel p,string text,Color? color=null)
        {
            var l=LabelText(text,10,false,color??Muted); l.Margin=new Padding(0,0,0,14); Add(p,l);
            Action size=()=>l.MaximumSize=new Size(Math.Max(220,p.ClientSize.Width-p.Padding.Horizontal-6),0);
            p.SizeChanged+=(s,e)=>size(); size();
        }
        private void ClearRoot()
        { AcceptButton=null; while(Controls.Count>0){var c=Controls[0]; Controls.Remove(c); c.Dispose();} }
        private void BuildShell(string sub)
        {
            ClearRoot(); shell=new TableLayoutPanel {Dock=DockStyle.Fill, ColumnCount=1, RowCount=2, BackColor=Canvas, Margin=new Padding(0)};
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); shell.RowStyles.Add(new RowStyle(SizeType.AutoSize)); shell.RowStyles.Add(new RowStyle(SizeType.Percent,100)); Controls.Add(shell);
            var header=new TableLayoutPanel {Dock=DockStyle.Fill,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,ColumnCount=2,RowCount=1,BackColor=Teal,Padding=new Padding(28,14,24,8),Margin=new Padding(0)};
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var brand=Stack(); brand.BackColor=Teal; Add(brand,LabelText("ACADEMIC INTEGRITY  /  STUDENT PROJECT",9,true,PortalTheme.ColorValue("header-muted"))); Add(brand,LabelText(sub,21,true,Color.White)); header.Controls.Add(brand,0,0);
            var right=new FlowLayoutPanel {AutoSize=true,WrapContents=false,Anchor=AnchorStyles.Right,BackColor=Teal,Margin=new Padding(0)};
            if(session!=null){identity=LabelText(RoleName(session.Role)+(session.Role==DemoRole.Student?" · "+session.StudentNumber:""),10,true,Color.White); identity.Margin=new Padding(0,12,14,0); right.Controls.Add(identity); right.Controls.Add(ButtonText("Sign out",()=>{if(Discard()){session=null;current=null;dirty=false;ShowLogin();}}));} else {right.Controls.Add(LabelText("TRU-inspired • Demo only",10,true,Color.White));}
            header.Controls.Add(right,1,0); shell.Controls.Add(header,0,0);
        }
        private static string RoleName(DemoRole r){return r==DemoRole.Chair?"Department chair":r.ToString();}
        private void ShowLogin()
        {
            dirty=false; BuildShell("Case Management Portal");
            var host=new Panel {Dock=DockStyle.Fill,AutoScroll=true,BackColor=Canvas}; shell.Controls.Add(host,0,1);
            var layout=new TableLayoutPanel {AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,ColumnCount=2,RowCount=1,Padding=new Padding(0),BackColor=Canvas,Margin=new Padding(0)};
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,52)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,48));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); host.Controls.Add(layout);
            Action fitLogin=()=>{int w=Math.Max(600,Math.Min(1080,host.ClientSize.Width-56-SystemInformation.VerticalScrollBarWidth));layout.MinimumSize=Size.Empty;layout.MaximumSize=Size.Empty;layout.MinimumSize=new Size(w,0);layout.MaximumSize=new Size(w,0);layout.Width=w;layout.Location=new Point(Math.Max(0,(host.ClientSize.Width-w)/2),28);};
            host.SizeChanged+=(sender,e)=>fitLogin(); fitLogin();
            var intro=Stack(32); intro.BackColor=Teal; intro.Margin=new Padding(0); intro.Dock=DockStyle.Fill; layout.Controls.Add(intro,0,0);
            Add(intro,LabelText("ACADEMIC INTEGRITY",10,true,PortalTheme.ColorValue("header-muted")));
            Add(intro,LabelText("Case Management Portal",30,true,Color.White));
            Wrapped(intro,"A single workspace for reports, student responses and academic review.",Color.White);
            Add(intro,LabelText("01   Report an incident",14,true,Color.White));
            Wrapped(intro,"Create and release a case with its own reference number.",PortalTheme.ColorValue("header-muted"));
            Add(intro,LabelText("02   Respond and review",14,true,Color.White));
            Wrapped(intro,"Complete your assigned sections and track each stage.",PortalTheme.ColorValue("header-muted"));
            Add(intro,LabelText("Educational prototype",11,true,Color.White));
            Wrapped(intro,"Inspired by myTRU. Not an official university service; use fictional information only.",PortalTheme.ColorValue("header-muted"));
            var card=Stack(32); card.Margin=new Padding(0); card.Dock=DockStyle.Fill; layout.Controls.Add(card,1,0);
            Add(card,LabelText("Sign in",26,true)); Wrapped(card,"Choose a demo account or enter the sample credentials below.");
            var chooser=new ComboBox {DropDownStyle=ComboBoxStyle.DropDownList,Font=PortalTheme.FontValue(12),Margin=new Padding(0,0,0,14),FlatStyle=FlatStyle.Flat,BackColor=Surface,ForeColor=Ink}; chooser.Items.AddRange(new object[]{"Choose a demo account","Faculty","Student DEMO-001","Student DEMO-002","Department chair","Dean"});chooser.SelectedIndex=0;Add(card,chooser);
            Add(card,LabelText("Demo username",10,true));var user=PortalTheme.TextInput(false,false);user.Margin=new Padding(0,0,0,14);Add(card,user);Add(card,LabelText("Demo password",10,true));var pass=PortalTheme.TextInput(false,false);pass.UseSystemPasswordChar=true;pass.Margin=new Padding(0,0,0,16);Add(card,pass);
            chooser.SelectedIndexChanged+=(s,e)=>{ string[] names={"","faculty","stu-DEMO-001","stu-DEMO-002","chair","dean"};string[] passwords={"","faculty","student","student","chair","dean"};user.Text=names[chooser.SelectedIndex];pass.Text=passwords[chooser.SelectedIndex];};
            var sign=ButtonText("Sign in to demo  →",()=>{var next=DemoSession.Login(user.Text,pass.Text);if(next==null){MessageBox.Show(this,"Invalid demo credentials. Choose a sample account.","Sign in");return;}session=next;pass.Clear();ShowDashboard();},true);Add(card,sign);AcceptButton=sign;user.AccessibleName="Demo username";pass.AccessibleName="Demo password";chooser.AccessibleName="Sample account";
            Rule(card); Wrapped(card,"Demo accounts only. Student sign-in: stu-DEMO-001 / student. A faculty member must release the matching case first.");
        }
        private bool Discard(){return !dirty || MessageBox.Show(this,"Discard unsaved changes?","Unsaved changes",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes;}
        private void ShowDashboard()
        {
            current=null;dirty=false;BuildShell("Case dashboard");
            var wrap=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=1,RowCount=4,Padding=new Padding(28,22,28,16),BackColor=Canvas};wrap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));wrap.RowStyles.Add(new RowStyle(SizeType.AutoSize));wrap.RowStyles.Add(new RowStyle(SizeType.AutoSize));wrap.RowStyles.Add(new RowStyle(SizeType.AutoSize));wrap.RowStyles.Add(new RowStyle(SizeType.Percent,100));shell.Controls.Add(wrap,0,1);
            var heading=Stack();heading.BackColor=Canvas;Add(heading,LabelText(session.Role==DemoRole.Student?"My cases":"Case workspace",25,true));Wrapped(heading,session.Role==DemoRole.Student?"Review your released cases and complete your response.":"Open a case to see its current stage and the actions available to your role.");wrap.Controls.Add(heading,0,0);
            var actions=new FlowLayoutPanel {Dock=DockStyle.Fill,AutoSize=true,WrapContents=true,Margin=new Padding(0,6,0,10)};
            if(session.Role==DemoRole.Faculty)actions.Controls.Add(ButtonText("+  Create new case",()=>{current=new CaseRecord{ReportDate=Today(),FacultySignedDate=Today()};page=CasePage.Report;ShowCase();},true));
            actions.Controls.Add(ButtonText("Open selected case",OpenSelected,true));if(session.Role==DemoRole.Faculty){actions.Controls.Add(ButtonText("Release selected draft",ReleaseSelectedDraft,true));actions.Controls.Add(ButtonText("Delete draft",DeleteSelected));}actions.Controls.Add(ButtonText("Refresh",ShowDashboard));wrap.Controls.Add(actions,0,1);
            var searchRow=new TableLayoutPanel {Dock=DockStyle.Fill,AutoSize=true,ColumnCount=3,RowCount=2,Margin=new Padding(0,0,0,10)};
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            searchRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));searchRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var searchLabel=LabelText("Search by case ID, student number, name or course",10,false,Muted);
            searchRow.Controls.Add(searchLabel,0,0);searchRow.SetColumnSpan(searchLabel,3);
            search=PortalTheme.TextInput(false,false);search.Anchor=AnchorStyles.Left|AnchorStyles.Right;search.Margin=new Padding(0,0,10,0);search.AccessibleName="Search by case ID, student number, name or course";
            searchRow.Controls.Add(search,0,1);
            var searchButton=ButtonText("Search",SearchCases,true);searchRow.Controls.Add(searchButton,1,1);
            searchRow.Controls.Add(ButtonText("Clear",()=>{search.Clear();SearchCases();search.Focus();}),2,1);
            AcceptButton=searchButton;wrap.Controls.Add(searchRow,0,2);
            grid=new DataGridView {Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,AutoGenerateColumns=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,RowHeadersVisible=false,BackgroundColor=Color.White,BorderStyle=BorderStyle.FixedSingle,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,EnableHeadersVisualStyles=false,ColumnHeadersHeight=42,RowTemplate={Height=40}};
            grid.GridColor=Line;grid.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor=Teal;grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font=PortalTheme.FontValue(10,true);grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(8,4,8,4);
            grid.DefaultCellStyle.Font=PortalTheme.FontValue(10);grid.DefaultCellStyle.ForeColor=Ink;grid.DefaultCellStyle.BackColor=Surface;
            grid.DefaultCellStyle.Padding=new Padding(8,4,8,4);grid.DefaultCellStyle.SelectionBackColor=PortalTheme.ColorValue("selection");
            grid.DefaultCellStyle.SelectionForeColor=Ink;grid.AlternatingRowsDefaultCellStyle.BackColor=PortalTheme.ColorValue("alternate");
            grid.RowTemplate.Height=Math.Max(44,grid.Font.Height+18);grid.ColumnHeadersHeight=Math.Max(44,grid.Font.Height+18);
            grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            string[] columns={"Case reference","Student number","Student name","Course","Workflow status"};
            float[] widths={105,105,140,125,140};for(int col=0;col<columns.Length;col++)grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=columns[col],FillWeight=widths[col],MinimumWidth=80,SortMode=DataGridViewColumnSortMode.NotSortable});
            wrap.Controls.Add(grid,0,3);listHint=LabelText("",10,false,Muted);Add(heading,listHint);
            caseCounts=LabelText("",11,true,Accent);Add(heading,caseCounts);
            SearchCases();search.TextChanged+=(s,e)=>FillGrid();grid.CellDoubleClick+=(s,e)=>{if(e.RowIndex>=0)OpenSelected();};
        }
        private void SearchCases()
        {
            try { cases=repository.List(session); }
            catch(Exception ex) { cases=new List<CaseRecord>();Error(ex); }
            caseCounts.Text=cases.Count+" visible cases  ·  "+cases.Count(c=>c.Status=="Dean review complete")+" review complete  ·  "+cases.Count(c=>c.Status=="Draft")+" drafts";
            FillGrid();
        }
        private void FillGrid()
        {
            grid.Rows.Clear();string q=search.Text.Trim();foreach(var c in cases.Where(x=>string.Join(" ",x.DisplayId,x.StudentNumber,x.StudentName,x.Course,x.Status).IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0)){int i=grid.Rows.Add(c.DisplayId,c.StudentNumber,c.StudentName,c.Course,c.Status);grid.Rows[i].Tag=c.Id;}
            if(listHint!=null && !listHint.IsDisposed)
            {
                if(cases.Count==0)
                    listHint.Text=session.Role==DemoRole.Student?"No released cases for "+session.StudentNumber+". Ask faculty to release the report to this exact student number, then click Refresh.":session.Role==DemoRole.Faculty?"No cases yet. Create a report, then release it to the matching student.":"No cases have reached your review stage yet. Click Refresh after the previous role submits.";
                else if(grid.Rows.Count==0) listHint.Text="No matching cases. Clear the search to see all cases available to your role.";
                else listHint.Text=session.Role==DemoRole.Faculty?"A draft is private. Select it and click Release selected draft to share it with the matching student.":grid.Rows.Count+" matching case(s). Select a case and open it.";
            }
        }
        private void ReleaseSelectedDraft()
        {
            if(grid.CurrentRow==null){MessageBox.Show(this,"Select a draft case first.");return;}
            try
            {
                var selected=repository.Get(session,(string)grid.CurrentRow.Tag);
                if(session.Role!=DemoRole.Faculty || selected.Status!="Draft") { MessageBox.Show(this,"Select a case with Draft status.");return; }
                if(!selected.SupportPersonAdvised || !selected.WrittenStatementAdvised)
                {
                    current=selected;page=CasePage.Report;ShowCase();
                    MessageBox.Show(this,"This saved draft has "+((selected.SupportPersonAdvised?1:0)+(selected.WrittenStatementAdvised?1:0))+" of 2 student notices confirmed. Select Yes for each notice that has been given, then click Release to student inside the report. Your other saved fields are preserved.","Confirm student notices",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    FocusMissingNotice();return;
                }
                if(MessageBox.Show(this,"Release "+selected.DisplayId+" to student "+selected.StudentNumber+"? The submitted report becomes read-only.","Confirm release",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
                try
                {
                    // Use exactly the same ownership and required-field validation as the report page.
                    var released=repository.Save(session,selected,CasePage.Report,true);
                    SearchCases();
                    MessageBox.Show(this,"Case "+released.DisplayId+" released to "+released.StudentNumber+".\nStudent demo login: stu-"+released.StudentNumber+" / student.\nSign in as that student and click Search or Refresh.","Released to student",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                catch(InvalidOperationException ex)
                {
                    current=repository.Get(session,selected.Id);page=CasePage.Report;ShowCase();
                    MessageBox.Show(this,ex.Message+"\n\nComplete the report, then click Release to student.","Release not completed",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                }
            }
            catch(Exception ex){Error(ex);}
        }
        private void OpenSelected(){if(grid.CurrentRow==null){MessageBox.Show(this,"Select a case first.");return;}try{current=repository.Get(session,(string)grid.CurrentRow.Tag);page=session.Role==DemoRole.Chair?CasePage.ChairReview:session.Role==DemoRole.Dean?CasePage.DeanReview:session.Role==DemoRole.Faculty&&!string.IsNullOrEmpty(current.ReleasedDate)&&!current.FacultyReview.Submitted?CasePage.FacultyReview:CasePage.Report;ShowCase();}catch(Exception ex){Error(ex);}}
        private void DeleteSelected(){if(grid.CurrentRow==null){MessageBox.Show(this,"Select a draft case first.");return;}if(MessageBox.Show(this,"Permanently delete this fictional draft? Released cases are protected.","Delete draft",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;try{repository.DeleteDraft(session,(string)grid.CurrentRow.Tag);ShowDashboard();}catch(Exception ex){Error(ex);}}
        private static string Today(){return DateTime.Today.ToString("yyyy-MM-dd");}
        private void Error(Exception ex){MessageBox.Show(this,ex.Message,"Academic Integrity Demo",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        private CasePage[] VisiblePages(){return Pages.Where(p=>CaseRepository.CanView(session.Role,p)).ToArray();}
        private void Navigate(CasePage next){if(Discard()){dirty=false;page=next;ShowCase();}}
        private void ShowCase()
        {
            dirty=false;inputs.Clear();BuildShell("Case workspace");
            body=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=2,Margin=new Padding(0),BackColor=Canvas};body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,246));body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));body.RowStyles.Add(new RowStyle(SizeType.Percent,100));body.RowStyles.Add(new RowStyle(SizeType.Absolute,112));shell.Controls.Add(body,0,1);
            sidebar=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,BackColor=Surface,Padding=new Padding(14,18,10,12)};body.Controls.Add(sidebar,0,0);body.SetRowSpan(sidebar,2);
            sidebar.Controls.Add(ButtonText("←  All cases",()=>{if(Discard())ShowDashboard();})); sidebar.Controls.Add(LabelText(current.Revision==0?"NEW CASE":current.DisplayId,15,true));sidebar.Controls.Add(LabelText(current.Status,10,true,Accent));sidebar.Controls.Add(LabelText("WORKFLOW",10,true,Muted));
            if(page==CasePage.Report && CaseRepository.CanEdit(session,current,page))
                sidebar.Controls.Add(ButtonText("Release to student",()=>Save(true),true));
            foreach(var p in VisiblePages()){var local=p;var b=ButtonText(PageNames[(int)p],()=>Navigate(local),p==page);b.AutoSize=false;b.Width=206;b.Height=46;b.TextAlign=ContentAlignment.MiddleLeft;b.Padding=new Padding(10,0,0,0);b.Enabled=current.Revision>0||p==CasePage.Report;sidebar.Controls.Add(b);}
            scroll=new Panel{Dock=DockStyle.Fill,AutoScroll=true,BackColor=Canvas,Padding=new Padding(22,18,22,16)};body.Controls.Add(scroll,1,0);fields=Stack(28);scroll.Controls.Add(fields);bool edit=CaseRepository.CanEdit(session,current,page);
            Add(fields,LabelText(PageNames[(int)page].Substring(4),25,true));Wrapped(fields,(current.Revision==0?"New case":current.DisplayId+"  •  "+current.StudentName+"  •  "+current.StudentNumber)+"    |    "+(edit?"Editable for your role":"Read-only for your role or workflow stage"),Accent);Rule(fields);
            switch(page){case CasePage.Report:ReportFields(edit);break;case CasePage.StudentReview:ReviewFields(current.StudentReview,edit);break;case CasePage.FacultyReview:ReviewFields(current.FacultyReview,edit);break;case CasePage.ChairReview:ReviewFields(current.ChairReview,edit);break;case CasePage.DeanReview:ReviewFields(current.DeanReview,edit);break;case CasePage.FacultyComments:Wrapped(fields,"Additional comments, supporting evidence references and sanction rationale from the faculty member.");Field("comments","Faculty comments",current.FacultyComments,edit,true);break;case CasePage.StudentComments:Wrapped(fields,"Your own written statement. Save it before the dean completes the review. Faculty cannot open or edit this page in the application. The department chair and dean can read it for review.");Field("comments","Student comments",current.StudentComments,edit,true);break;}
            footer=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.LeftToRight,WrapContents=true,BackColor=Surface,Padding=new Padding(14,12,8,5)};body.Controls.Add(footer,1,1);var visible=VisiblePages();int i=Array.IndexOf(visible,page);
            var prev=ButtonText("← Previous",()=>Navigate(visible[i-1]));prev.Enabled=i>0&&current.Revision>0;footer.Controls.Add(prev);
            if(edit){footer.Controls.Add(ButtonText(page==CasePage.Report?"Save private draft":"Save draft",()=>Save(false)));if((int)page<=4)footer.Controls.Add(ButtonText(page==CasePage.Report?"Release to student":"Submit step",()=>Save(true),true));}
            var next=ButtonText("Next →",()=>Navigate(visible[i+1]));next.Enabled=i<visible.Length-1&&current.Revision>0;footer.Controls.Add(next);dirty=false;
        }
        private void Field(string key,string title,string value,bool edit,bool multi=false)
        { FieldIn(fields,key,title,value,edit,multi); }
        private void FieldIn(TableLayoutPanel parent,string key,string title,string value,bool edit,bool multi=false)
        {
            Add(parent,LabelText(title,10,true));var t=PortalTheme.TextInput(multi,!edit);t.Text=value??"";t.AccessibleName=title;t.Margin=new Padding(0,0,0,18);inputs.Add(key,t);Add(parent,t);if(edit)t.TextChanged+=(s,e)=>dirty=true;
        }
        private void Pair(string firstKey,string firstTitle,string firstValue,string secondKey,string secondTitle,string secondValue,bool edit)
        {
            var row=new TableLayoutPanel {AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Dock=DockStyle.Top,ColumnCount=2,RowCount=1,Margin=new Padding(0)};
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));row.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var left=Stack();left.Margin=new Padding(0,0,10,0);var right=Stack();right.Margin=new Padding(10,0,0,0);
            row.Controls.Add(left,0,0);row.Controls.Add(right,1,0);FieldIn(left,firstKey,firstTitle,firstValue,edit);FieldIn(right,secondKey,secondTitle,secondValue,edit);Add(fields,row);
        }
        // Explicit native selection avoids clipped checkbox captions and ambiguity.
        private void Notice(string key,string title,bool value,bool edit)
        {
            var label=LabelText(title,11,true);Add(fields,label);
            var choice=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,
                Enabled=edit,Font=PortalTheme.FontValue(12),FlatStyle=FlatStyle.Flat,
                ForeColor=Ink,BackColor=edit?Surface:PortalTheme.ColorValue("readonly"),
                Margin=new Padding(0,0,0,16),AccessibleName=title};
            choice.Items.AddRange(new object[]{"Not confirmed","Yes - student has been advised"});
            choice.SelectedIndex=value?1:0;
            inputs.Add(key,choice);Add(fields,choice);
            if(edit)choice.SelectedIndexChanged+=(s,e)=>dirty=true;
        }
        private void FocusMissingNotice()
        {
            if(page!=CasePage.Report || !inputs.ContainsKey("support") || !inputs.ContainsKey("written"))return;
            string key=!Checked("support")?"support":!Checked("written")?"written":null;
            if(key==null)return;
            var control=inputs[key];
            scroll.ScrollControlIntoView(control);control.Focus();
        }
        private void Decision(string title,string value,bool edit){Add(fields,LabelText(title,10,true));var c=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Enabled=edit,Font=PortalTheme.FontValue(12),FlatStyle=FlatStyle.Flat,ForeColor=Ink,BackColor=edit?Surface:PortalTheme.ColorValue("readonly"),Margin=new Padding(0,0,0,15),AccessibleName=title};c.Items.AddRange(new object[]{"","Yes","No"});c.SelectedItem=value??"";inputs.Add("decision",c);Add(fields,c);if(edit)c.SelectedIndexChanged+=(s,e)=>dirty=true;}
        private string Value(string key){return inputs[key].Text.Trim();}
        private bool Checked(string key){return ((ComboBox)inputs[key]).SelectedIndex==1;}
        private void ReportFields(bool edit)
        {
            Wrapped(fields,"Step 1 · Faculty member. Report one alleged violation per case, with supporting evidence. Fields marked * are required to release the report. Use fictional data only.");
            if(edit) Wrapped(fields,"A draft is visible only to faculty. To make this case available to the student, fill in the required fields and click Release to student at the bottom. The student's demo sign-in must match the student number exactly.",Accent);
            Add(fields,LabelText("Student details",16,true));Pair("number","Student number * (DEMO-001)",current.StudentNumber,"name","Student name *",current.StudentName,edit);Field("email","Student email *",current.StudentEmail,edit);Rule(fields);
            Add(fields,LabelText("Required student notices",16,true));
            Wrapped(fields,"Both notices must be confirmed before release. Select Yes only after the student has been advised. Save private draft to retain your selections, or Release to student to save and submit together.",Accent);
            Notice("support","1. Support person notice * - Student advised they may bring a support person to the meeting.",current.SupportPersonAdvised,edit);
            Notice("written","2. Written statement notice * - Student advised they may submit a written statement to the committee.",current.WrittenStatementAdvised,edit);
            Rule(fields);
            Add(fields,LabelText("Course and incident",16,true));Pair("faculty","Faculty member name *",current.FacultyName,"reportDate","Report date * (YYYY-MM-DD)",current.ReportDate,edit);Pair("course","Course name and number *",current.Course,"assignment","Assignment or exam *",current.Assignment,edit);Pair("department","Department *",current.Department,"term","Term or semester *",current.Term,edit);Field("description","Description of alleged violation *",current.Description,edit,true);Field("sanction","Recommended sanction (optional)",current.Sanction,edit,true);Field("evidence","Supporting evidence references / description * (fictional; no upload)",current.Evidence,edit,true);Rule(fields);
            Add(fields,LabelText("Faculty sign-off",16,true));Field("signature","Faculty typed signature * (demo only)",current.FacultySignature,edit);Pair("signedName","Faculty name *",current.FacultySignedName,"signedDate","Date signed * (YYYY-MM-DD)",current.FacultySignedDate,edit);
        }
        private void ReviewFields(Review r,bool edit)
        {
            if(page==CasePage.StudentReview){Wrapped(fields,"Step 2 · Student. Review the report and evidence references, acknowledge whether you have reviewed them, and respond within seven days. You may add a separate written statement and seek assistance or appeal under the applicable policy.");Decision("Have you reviewed the information and evidence? *",r.Decision,edit);Field("email","Student email *",r.Email,edit);}
            else if(page==CasePage.FacultyReview){Wrapped(fields,"Step 3 · Faculty. Verify the student response or document no response after seven days, then forward for department chair review. Student response status: "+(current.StudentReview.Submitted?"Submitted":"Not submitted"));Field("comments","Follow-up / no-response explanation",r.Comments,edit,true);}
            else {Wrapped(fields,page==CasePage.ChairReview?"Step 4 · Department chair. Review the case and evidence before forwarding to the dean.":"Step 5 · Dean. Review the case before submission to the committee. This demo does not send cases externally.");Decision("Do you agree with the particulars of the case? *",r.Decision,edit);Field("explanation","Explanation if No",r.Explanation,edit,true);Field("comments","Review comments",r.Comments,edit,true);}
            Field("reviewName","Name *",r.Name,edit);Field("reviewSignature","Typed signature * (demo only)",r.Signature,edit);Field("reviewDate","Date * (YYYY-MM-DD)",string.IsNullOrEmpty(r.Date)&&edit?Today():r.Date,edit);
        }
        private void Save(bool submit)
        {
            try
            {
                if(submit && page==CasePage.Report && (!Checked("support") || !Checked("written")))
                {
                    MessageBox.Show(this,"Both student notices must be confirmed. Select Yes for each notice that has been given, then click Release to student. Your current entries have not been discarded.","Confirm student notices",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    FocusMissingNotice();return;
                }
                if(submit&&MessageBox.Show(this,page==CasePage.Report?"Release this report to student "+DemoSession.NormalizeStudentNumber(Value("number"))+"? It becomes read-only and appears in the matching student's dashboard.":"Submit this step? Its fields become read-only after submission.","Confirm submission",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
                // Work on the UI model; the repository independently enforces field ownership.
                if(page==CasePage.Report){current.StudentNumber=Value("number");current.StudentName=Value("name");current.StudentEmail=Value("email");current.FacultyName=Value("faculty");current.ReportDate=Value("reportDate");current.Course=Value("course");current.Assignment=Value("assignment");current.Department=Value("department");current.Term=Value("term");current.Description=Value("description");current.Sanction=Value("sanction");current.Evidence=Value("evidence");current.SupportPersonAdvised=Checked("support");current.WrittenStatementAdvised=Checked("written");current.FacultySignature=Value("signature");current.FacultySignedName=Value("signedName");current.FacultySignedDate=Value("signedDate");}
                else if(page==CasePage.FacultyComments)current.FacultyComments=Value("comments");else if(page==CasePage.StudentComments)current.StudentComments=Value("comments");
                else{var r=new Review{Name=Value("reviewName"),Signature=Value("reviewSignature"),Date=Value("reviewDate"),Decision=inputs.ContainsKey("decision")?Value("decision"):"",Email=inputs.ContainsKey("email")?Value("email"):"",Explanation=inputs.ContainsKey("explanation")?Value("explanation"):"",Comments=inputs.ContainsKey("comments")?Value("comments"):""};switch(page){case CasePage.StudentReview:current.StudentReview=r;break;case CasePage.FacultyReview:current.FacultyReview=r;break;case CasePage.ChairReview:current.ChairReview=r;break;case CasePage.DeanReview:current.DeanReview=r;break;}}
                current=repository.Save(session,current,page,submit);dirty=false;
                if(page==CasePage.Report)
                {
                    if(submit){MessageBox.Show(this,"Case "+current.DisplayId+" released to "+current.StudentNumber+".\nStudent sign-in: stu-"+current.StudentNumber+" / student (demo).\nThe student can now open this case after signing in and refreshing.","Released to student",MessageBoxButtons.OK,MessageBoxIcon.Information);ShowDashboard();}
                    else {ShowCase();MessageBox.Show(this,"Draft saved. Student notices confirmed: "+((current.SupportPersonAdvised?1:0)+(current.WrittenStatementAdvised?1:0))+" of 2. The draft is private until you click Release to student.","Private draft saved");}
                }
                else {ShowCase();MessageBox.Show(this,submit?"Step submitted successfully.":"Saved successfully.","Case saved");}
            }catch(Exception ex){Error(ex);}
        }
    }
}
