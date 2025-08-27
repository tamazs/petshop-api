using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace apidemo;

public class Pet
{
    public int Id { get; set; }
    public string PetName { get; set; } = "";
}

[ApiController]
[Route("api/[controller]")]
[ResponseCache(Duration = 0, NoStore = true)]
public class PetController : ControllerBase
{
    private readonly MyFakeDb db;
    
    public PetController(MyFakeDb db)
    {
        this.db = db;
    }
    
    [HttpGet]
    public ActionResult<List<Pet>> GetAllPets()
    {
        return db.MyPets;
    }
    
    [HttpGet("{id}")]
    public ActionResult<Pet> GetPet(int id)
    {
        var pet = db.MyPets.FirstOrDefault(p => p.Id == id);
        if (pet == null)
        {
            return NotFound();
        }
        return pet;
    }

    [HttpPost]
    public ActionResult<Pet> CreatePet([FromBody] Pet pet)
    {
        if (string.IsNullOrWhiteSpace(pet.PetName) || pet.PetName.Length < 3)
        {
            return BadRequest("Pet name is required and it must contain at least three characters");
        }
        
        pet.Id = db.MyPets.Max(p => p.Id) + 1;
        db.MyPets.Add(pet);
        
        return CreatedAtAction(nameof(GetPet), new { id = pet.Id }, pet);
    }

    [HttpPut("{id}")]
    public ActionResult<Pet> UpdatePet([FromBody] Pet pet, int id)
    {
        var existingPet = db.MyPets.FirstOrDefault(p => p.Id == id);
        if (existingPet == null)
        {
            return NotFound();
        }
        existingPet.PetName = pet.PetName;
        return existingPet;
    }

    [HttpDelete("{id}")]
    public ActionResult DeletePet(int id)
    {
        var existingPet = db.MyPets.FirstOrDefault(p => p.Id == id);
        if (existingPet == null)
        {
            return NotFound();
        }
        db.MyPets.Remove(existingPet);
        return NoContent();
    }
}