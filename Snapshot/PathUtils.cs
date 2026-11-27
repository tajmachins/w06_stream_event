namespace Snapshot;

public static class PathUtils
{
    

public static bool IsInside(string path, string directory)
{
    string relative = Path.GetRelativePath(Path.GetFullPath(directory),  Path.GetFullPath(path));
    bool outside = relative == ".."
                   || relative.StartsWith(".." + Path.DirectorySeparatorChar)
                   || Path.IsPathRooted(relative);
    return !outside;

}}