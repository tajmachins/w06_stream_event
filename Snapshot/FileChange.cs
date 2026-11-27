namespace Snapshot;


    public enum ChangeKind
    {
        Unchanged,
        New,
        Modified,
        Deleted,
    }

    public sealed record FileChange(string Path, ChangeKind Kind);
    public static class ChangeKindExtensions
    {
        public static char ToSymbol(this ChangeKind kind)
        {
            switch (kind)
            {
                case ChangeKind.Unchanged:
                    return ' ';
                case ChangeKind.New:
                    return '+';
                case ChangeKind.Modified:
                    return '~';
                case ChangeKind.Deleted:
                    return '-';
                default:
                    return ' ';
            }

        }
    }
