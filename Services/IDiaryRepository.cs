using GunlukUygulamasi.Models;

namespace GunlukUygulamasi.Services;

/// <summary>
/// Günlük kayıtlarını saklama ve okuma soyutlaması (Polymorphism).
/// </summary>
public interface IDiaryRepository
{
    Task<IReadOnlyList<DiaryEntry>> LoadAllAsync(CancellationToken cancellationToken = default);
    Task SaveAllAsync(IEnumerable<DiaryEntry> entries, CancellationToken cancellationToken = default);
}
