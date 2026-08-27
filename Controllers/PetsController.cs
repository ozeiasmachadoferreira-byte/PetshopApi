using Microsoft.AspNetCore.Mvc;
using PetshopApi.Models;

namespace PetshopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PetsController : ControllerBase
    {
        [HttpGet("{id}")]
        public IActionResult GetPetById(string id)
        {
            var pet = Database.Pets.FirstOrDefault(p => p.Id == id);
            return Ok(pet);
        }

        [HttpPut("{id}")]
        public IActionResult UpdatePet(string id, [FromBody] PetUpdateDto petUpdateDto)
        {
            // Remover verificação de null se não for necessária
            // O ASP.NET Core vai validar automaticamente

            var pet = Database.Pets.FirstOrDefault(p => p.Id == id);

            if (pet == null)
            {
                return NotFound("Pet não encontrado");
            }

            if (petUpdateDto != null)
            {
                if (petUpdateDto.Id != null)
                {
                    pet.Id = petUpdateDto.Id;
                }

                if (petUpdateDto.Name != null)
                {
                    pet.Name = petUpdateDto.Name;
                }

                if (petUpdateDto.Age.HasValue)
                {
                    pet.Age = petUpdateDto.Age.Value;
                }

                if (petUpdateDto.Size != null)
                {
                    pet.Size = petUpdateDto.Size;
                }
            }

            return Ok("Atualização realizada com sucesso");
        }

        [HttpDelete("{id}")]
        public IActionResult DeletePet(string id)
        {
            
            var petIndex = Database.Pets.FindIndex(p => p.Id == id);            
            if (petIndex >= 0)
            {
               
                Database.Pets.RemoveAt(petIndex);

                return Ok("Item deletado com sucesso");
            }
            else
            {
                return NotFound("Pet não encontrado");
            }
        }
    }
}