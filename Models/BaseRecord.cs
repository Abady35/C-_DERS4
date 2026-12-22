namespace GunlukUygulamasi.Models;

/// <summary>
/// Tüm kayıt türleri için soyut temel sınıf (Kalıtım &amp; Kapsülleme).
/// </summary>
public abstract class BaseRecord
{
    private Guid _id;
    private DateTime _createdAt;

    public Guid Id
    {
        get => _id;
        init => _id = value == Guid.Empty ? Guid.NewGuid() : value;
    }

    public DateTime CreatedAt
    {
        get => _createdAt;
        init => _createdAt = value == default ? DateTime.Now : value;
    }

    public string FormattedDate => CreatedAt.ToString("dd.MM.yyyy HH:mm");

    protected BaseRecord()
    {
        _id = Guid.NewGuid();
        _createdAt = DateTime.Now;
    }

    protected BaseRecord(Guid id, DateTime createdAt)
    {
        _id = id == Guid.Empty ? Guid.NewGuid() : id;
        _createdAt = createdAt == default ? DateTime.Now : createdAt;
    }

    /// <summary>
    /// Çok biçimlilik (Polymorphism): Alt sınıflar kendi özet formatını uygular.
    /// </summary>
    public abstract string GetSummary();
}
