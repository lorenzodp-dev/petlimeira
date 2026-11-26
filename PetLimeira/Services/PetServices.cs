using System;
using System.Collections.Generic;
using System.Text;
using PetLimeira.Models;
using PetLimeira.Data;
using Microsoft.EntityFrameworkCore;

namespace PetLimeira.Services
{
    public static class PetServices
    {
        public static List<Pet> ListarPets()
        {
            using var banco = new DataBaseContext();

            return banco.ControlePet
                        .Include(p => p.Tutor) 
                        .ToList();
        }

        public static void InserirPet(Pet novoPet)
        {
            using var banco = new DataBaseContext();

            banco.ControlePet.Add(novoPet);

            banco.SaveChanges();
        }

        public static void DeletarPet(Pet petDeletado)
        {
            using var banco = new DataBaseContext();

            banco.ControlePet.Remove(petDeletado);

            banco.SaveChanges();
        }
    }
}
