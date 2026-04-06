namespace DogsApi.Models;

public class DogBreed
{
    public string Breed { get; set; } = string.Empty;
    public List<string> SubBreeds { get; set; } = [];
}
