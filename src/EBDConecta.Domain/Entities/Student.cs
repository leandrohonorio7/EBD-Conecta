namespace EBDConecta.Domain.Entities;

public sealed class Student : TenantEntity
{
    public Guid? UserId { get; private set; }
    public string DisplayName { get; private set; } = string.Empty;
    public bool IsVisitor { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Student() { }

    public Student(Guid churchId, string displayName, Guid? userId = null, bool isVisitor = false)
    {
        if (churchId == Guid.Empty) throw new ArgumentException("ChurchId é obrigatório.");
        if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("Nome do aluno é obrigatório.");

        ChurchId = churchId;
        DisplayName = displayName.Trim();
        UserId = userId;
        IsVisitor = isVisitor;
    }

    public void UpdateDetails(string displayName, bool isVisitor)
    {
        if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("Nome do aluno é obrigatório.");
        DisplayName = displayName.Trim();
        IsVisitor = isVisitor;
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
