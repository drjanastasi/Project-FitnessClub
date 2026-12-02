using FitnessClub.Api.Data;
using FitnessClub.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Api.Repositories;

public interface ITrainerRepository
{
    Task<List<Trainer>> GetAllAsync(string? search);
    Task<Trainer?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? exceptId = null);
    Task<bool> HasWorkoutsAsync(int trainerId);
    Task AddAsync(Trainer trainer);
    Task SaveChangesAsync();
    Task DeleteAsync(Trainer trainer);
}

/// <summary>
/// Робота з тренерами через Entity Framework Core.
/// Email зберігається в нижньому регістрі (це робить сервіс), тому порівняння прямі.
/// </summary>
public class TrainerRepository : ITrainerRepository
{
    private readonly FitnessClubDbContext _db;

    public TrainerRepository(FitnessClubDbContext db)
    {
        _db = db;
    }

    public async Task<List<Trainer>> GetAllAsync(string? search)
    {
        IQueryable<Trainer> query = _db.Trainers.AsNoTracking();

        // Увага: у SQLite пошук чутливий до регістру для кирилиці.
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(t =>
                t.FirstName.Contains(s) ||
                t.LastName.Contains(s) ||
                t.Specialization.Contains(s));
        }

        return await query.OrderBy(t => t.Id).ToListAsync();
    }

    /// <summary>Тренер для зміни (EF відстежує його, SaveChangesAsync збереже зміни).</summary>
    public Task<Trainer?> GetByIdAsync(int id) =>
        _db.Trainers.FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> ExistsAsync(int id) =>
        _db.Trainers.AnyAsync(t => t.Id == id);

    public Task<bool> EmailExistsAsync(string email, int? exceptId = null)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return _db.Trainers.AnyAsync(t => t.Email == normalized && t.Id != exceptId);
    }

    public Task<bool> HasWorkoutsAsync(int trainerId) =>
        _db.Workouts.AnyAsync(w => w.TrainerId == trainerId);

    public async Task AddAsync(Trainer trainer)
    {
        _db.Trainers.Add(trainer);
        await _db.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => _db.SaveChangesAsync();

    public async Task DeleteAsync(Trainer trainer)
    {
        _db.Trainers.Remove(trainer);
        await _db.SaveChangesAsync();
    }
}
