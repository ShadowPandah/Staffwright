// Local MSBuild task fragment. Both the input and the final bytes are hash-checked in StaffSource.targets.
var commands = File.ReadAllLines(PatchFile);
if (commands.Length != 4 || commands[2] != "w" || commands[3] != "q")
    throw new InvalidDataException("The Staffwright ed patch must contain two insertions.");

var lines = File.ReadAllText(Original, Encoding.UTF8).Split('\n');
var pattern = new Regex(@"^(\d+)s/\^\.\\\{(\d+)\\\}/&(\.[^/]+)/$");
for (var n = 0; n < 2; n++)
{
    var edit = pattern.Match(commands[n]);
    if (!edit.Success)
        throw new InvalidDataException("Unrecognized command in Staffwright.patch.");
    int index = int.Parse(edit.Groups[1].Value) - 1;
    int column = int.Parse(edit.Groups[2].Value);
    if (index < 0 || index >= lines.Length || column < 0 || column > lines[index].Length)
        throw new InvalidDataException("An edit falls outside the pinned StaffGenerator source.");
    lines[index] = lines[index].Insert(column, edit.Groups[3].Value);
}

byte[] desired = new UTF8Encoding(false).GetBytes(string.Join("\r\n", lines));
if (!File.Exists(Destination) || !System.Linq.Enumerable.SequenceEqual(File.ReadAllBytes(Destination), desired))
{
    string temporary = Destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
    try
    {
        File.WriteAllBytes(temporary, desired);
        if (File.Exists(Destination))
            File.Replace(temporary, Destination, null);
        else
            File.Move(temporary, Destination);
    }
    finally
    {
        if (File.Exists(temporary))
            File.Delete(temporary);
    }
}
