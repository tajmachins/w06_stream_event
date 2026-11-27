namespace Snapshot;

public sealed class BackupSummary(IReadOnlyList<FileChange> changes)
{
    private IReadOnlyList<FileChange> Changes { get; } = changes;
    public int New => Count(ChangeKind.New);
    public int Modified => Count(ChangeKind.Modified);
    public int Deleted => Count(ChangeKind.Deleted);
    public int Unchanged => Count(ChangeKind.Unchanged);
    
    public override string ToString()
    {
        return $"New: {New}, modified: {Modified}, deleted: {Deleted}, unchanged: {Unchanged}, ";
    }
    
    
    private int Count(ChangeKind kind) => Changes.Count(change => change.Kind == kind);
}