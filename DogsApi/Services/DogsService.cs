using System.Text.Json;
using DogsApi.Models;

namespace DogsApi.Services;

public class DogsService : IDogsService
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly ILogger<DogsService> _logger;

    public DogsService(IWebHostEnvironment env, ILogger<DogsService> logger)
    {
        _filePath = Path.Combine(env.ContentRootPath, "dogs.json");
        _logger = logger;
    }

    public async Task<Dictionary<string, List<string>>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            var breeds = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json) ?? [];
            _logger.LogInformation("Retrieved {Count} breeds", breeds.Count);
            return breeds;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve breeds");
            throw;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<DogBreed?> GetByBreedAsync(string breed)
    {
        var breeds = await GetAllAsync();
        if (!breeds.TryGetValue(breed.ToLower(), out var subBreeds))
        {
            _logger.LogWarning("Breed {Breed} not found", breed);
            return null;
        }
        return new DogBreed { Breed = breed.ToLower(), SubBreeds = subBreeds };
    }

    public async Task<DogBreed> CreateAsync(DogBreed dogBreed)
    {
        await _lock.WaitAsync();
        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            var breeds = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json) ?? [];
            var breedKey = dogBreed.Breed.ToLower();
            
            if (breeds.ContainsKey(breedKey))
            {
                throw new InvalidOperationException($"Breed '{breedKey}' already exists");
            }
            
            breeds[breedKey] = dogBreed.SubBreeds;
            await SaveAsync(breeds);
            _logger.LogInformation("Created breed {Breed}", breedKey);
            return new DogBreed { Breed = breedKey, SubBreeds = dogBreed.SubBreeds };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create breed");
            throw;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> UpdateAsync(string breed, DogBreed dogBreed)
    {
        await _lock.WaitAsync();
        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            var breeds = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json) ?? [];
            var breedKey = breed.ToLower();
            
            if (!breeds.ContainsKey(breedKey)) return false;

            breeds[breedKey] = dogBreed.SubBreeds;
            await SaveAsync(breeds);
            _logger.LogInformation("Updated breed {Breed}", breedKey);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update breed {Breed}", breed);
            throw;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> DeleteAsync(string breed)
    {
        await _lock.WaitAsync();
        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            var breeds = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json) ?? [];
            var breedKey = breed.ToLower();
            
            if (!breeds.ContainsKey(breedKey)) return false;

            breeds.Remove(breedKey);
            await SaveAsync(breeds);
            _logger.LogInformation("Deleted breed {Breed}", breedKey);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete breed {Breed}", breed);
            throw;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task SaveAsync(Dictionary<string, List<string>> breeds)
    {
        var json = JsonSerializer.Serialize(breeds, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
    }
}
