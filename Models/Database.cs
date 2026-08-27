using System.Collections.Generic;
using PetshopApi.Models;

namespace PetshopApi.Models
{
    public static class Database
    {
        public static List<Pet> Pets = new List<Pet>
        {
            new Pet { Id = "p001", Name = "Rex", Age = 3, Size = "MEDIUM" },
            new Pet { Id = "p002", Name = "Max", Age = 5, Size = "LARGE" },
            new Pet { Id = "p003", Name = "Buddy", Age = 2, Size = "SMALL" }
    };
  }
}
