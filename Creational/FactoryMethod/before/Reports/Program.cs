// Program.cs: export this month's sales as Markdown
string[] rows = ["Month,Sales", "Jan,120", "Feb,135"];

new ReportExporter().Export("markdown", rows);

