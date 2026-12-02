using FitnessClub.Api.DTOs.Trainers;
using FitnessClub.Api.Exceptions;
using FitnessClub.Api.Mapping;
using FitnessClub.Api.Repositories;

namespace FitnessClub.Api.Services;

public interface ITrainerService
{
    Task<IReadOnlyList<TrainerDto>> GetAllAsync(string? search);
    Task<TrainerDto> GetByIdAsync(int id);
    Task<TrainerDto> CreateAsync(CreateTrainerDto dto);
    Task<TrainerDto> UpdateAsync(int id, UpdateTrainerDto dto);
    Task DeleteAsync(int id);
}

public class TrainerService : ITrainerService
{
    private readonly ITrainerRepository _trainers;

    public TrainerService(ITrainerRepository trainers)
    {
        _trainers = trainers;
    }

    public async Task<IReadOnlyList<TrainerDto>> GetAllAsync(string? search)
    {
        var items = await _trainers.GetAllAsync(search);
        return items.Select(t => t.ToDto()).ToList();
    }

    public async Task<TrainerDto> GetByIdAsync(int id)
    {
        var trainer = await _trainers.GetByIdAsync(id)
            ?? throw NotFound(id);
        return trainer.ToDto();
    }

    public async Task<TrainerDto> CreateAsync(CreateTrainerDto dto)
    {
        var email = NormalizeEmail(dto.Email);
        await EnsureEmailIsUniqueAsync(email);

        var trainer = dto.ToModel();
        trainer.Email = email;
        await _trainers.AddAsync(trainer);
        return trainer.ToDto();
    }

    public async Task<TrainerDto> UpdateAsync(int id, UpdateTrainerDto dto)
    {
        var trainer = await _trainers.GetByIdAsync(id)
            ?? throw NotFound(id);

        var email = NormalizeEmail(dto.Email);
        await EnsureEmailIsUniqueAsync(email, exceptId: id);

        trainer.FirstName = dto.FirstName.Trim();
        trainer.LastName = dto.LastName.Trim();
        trainer.Email = email;
        trainer.Phone = dto.Phone.Trim();
        trainer.Specialization = dto.Specialization.Trim();
        trainer.Experience = dto.Experience;

        await _trainers.SaveChangesAsync();
        return trainer.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        var trainer = await _trainers.GetByIdAsync(id)
            ?? throw NotFound(id);

        if (await _trainers.HasWorkoutsAsync(id))
            throw new ConflictException(
                "Тренера неможливо видалити: він веде тренування в розкладі. Спочатку видаліть або перепризначте його тренування.");

        await _trainers.DeleteAsync(trainer);
    }

    // ---------- допоміжні методи ----------

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private async Task EnsureEmailIsUniqueAsync(string email, int? exceptId = null)
    {
        if (await _trainers.EmailExistsAsync(email, exceptId))
            throw new ConflictException("Тренер з таким Email вже існує.");
    }

    private static NotFoundException NotFound(int id) =>
        new($"Тренера з id={id} не знайдено.");
}
