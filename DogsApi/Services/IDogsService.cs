using DogsApi.Models;

namespace DogsApi.Services;

public interface IDogsService
{
    Task<Dictionary<string, List<string>>> GetAllAsync();
    Task<DogBreed?> GetByBreedAsync(string breed);
    Task<DogBreed> CreateAsync(DogBreed dogBreed);
    Task<bool> UpdateAsync(string breed, DogBreed dogBreed);
    Task<bool> DeleteAsync(string breed);
}
