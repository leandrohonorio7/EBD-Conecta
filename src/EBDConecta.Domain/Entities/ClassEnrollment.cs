namespace EBDConecta.Domain.Entities;

public sealed class ClassEnrollment : TenantEntity
{
    public Guid ClassId { get; private set; }
    public Guid StudentId { get; private set; }
    public bool IsActive { get; private set; } = true;

    private ClassEnrollment() { }

    public ClassEnrollment(Guid churchId, Guid classId, Guid studentId)
    {
        if (churchId == Guid.Empty || classId == Guid.Empty || studentId == Guid.Empty)
            throw new ArgumentException("ChurchId, ClassId e StudentId são obrigatórios.");

        ChurchId = churchId;
        ClassId = classId;
        StudentId = studentId;
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }
}
