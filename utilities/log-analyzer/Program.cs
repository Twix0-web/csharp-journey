string[] lines = File.ReadAllLines("log.txt");
List<string> errorLines = new List<string>();
int errors = 0, warnings = 0, infos = 0;

foreach (string line in lines)
{
    if (line.Contains("ERROR")) {errors++; errorLines.Add(line); }
    else if(line.Contains("WARNING")) warnings++;
    else if(line.Contains("INFO")) infos++;
}

File.WriteAllText("report.txt", $"ERRORS = {errors} WARNING = {warnings} INFOS = {infos}");
File.WriteAllLines("error.txt", errorLines);