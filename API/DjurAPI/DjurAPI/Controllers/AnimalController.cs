using DjurAPI.DAL;
using DjurAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace DjurAPI.Controllers;


[ApiController]
[Route("api/[Controller]")]
public class AnimalController(AnimalManager animalManager) : ControllerBase
{
    [HttpGet]
    public async Task<List<Animal>> GetAnimals() => await animalManager.GetAll();

    [HttpGet("{id}")]
    public async Task<Animal> GetAnimal(int id) => await animalManager.GetById(id);

    [HttpPost]
    public async Task CreateAnimal([FromBody] Animal animal) => await animalManager.Create(animal);

    [HttpPut("{id}")]
    public async Task UpdateAnimal(int id, [FromBody] Animal animal) => await animalManager.Update(id, animal);

    [HttpDelete("{id}")]
    public async Task DeleteAnimal(int id) => await animalManager.Delete(id);
}
