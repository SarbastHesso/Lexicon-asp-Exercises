using DjurAPI.Models;

namespace DjurAPI.DAL;

public class AnimalManager
{
    private static List<Animal> animals = new List<Animal>()
    {
        new Animal {Id = 1, Species = "Cat", Weight = 4, Flying = false, Created = DateTime.Now},
        new Animal {Id = 2,  Species = "Fish", Weight = 2, Flying = false, Created = DateTime.Now},
        new Animal {Id = 3,  Species = "Bird", Weight = 1, Flying = true, Created = DateTime.Now}
    };

    public async Task<List<Animal>> GetAll()
    {
        return await Task.FromResult(animals);
    }

    public async Task<Animal> GetById(int id)
    {
        var animal = animals.SingleOrDefault(a => a.Id == id);
        return await Task.FromResult(animal);
    }

    public async Task Create(Animal animal)
    {
        animal.Id = animals.Any()
        ? animals.Max(a => a.Id ?? 0) + 1
        : 1;

        animal.Created = DateTime.Now;
        animals.Add(animal);
        await Task.CompletedTask;
    }

    public async Task Update(int id, Animal animal)
    {
        var existAnimal = animals.Where(a => a.Id == id).SingleOrDefault();
        if (existAnimal != null)
        {
            existAnimal.Species = animal.Species;
            existAnimal.Weight = animal.Weight;
            existAnimal.Flying = animal.Flying;
        }
        await Task.CompletedTask;
    }

    public async Task Delete(int id)
    {
        var existAnimal = animals.Where(a => a.Id == id).SingleOrDefault();
        if (existAnimal != null)
        {
            animals.Remove(existAnimal);
        }
        await Task.CompletedTask;
    }
}
