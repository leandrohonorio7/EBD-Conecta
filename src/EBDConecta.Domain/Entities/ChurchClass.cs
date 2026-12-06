namespace EBDConecta.Domain.Entities;

public sealed class ChurchClass : TenantEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? AgeRange { get; private set; }
    public string? Theme { get; private set; }
    public bool IsActive { get; private set; } = true;

    private ChurchClass() { }

    public ChurchClass(Guid churchId, string name, string? ageRange = null, string? theme = null)
    {
        if (churchId == Guid.Empty) throw new ArgumentException("ChurchId é obrigatório.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Nome da turma é obrigatório.");

        ChurchId = churchId;
        Name = name.Trim();
        AgeRange = ageRange?.Trim();
        Theme = theme?.Trim();
    }

    public void UpdateDetails(string name, string? ageRange, string? theme)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Nome da turma é obrigatório.");
        Name = name.Trim();
        AgeRange = ageRange?.Trim();
        Theme = theme?.Trim();
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }
}
