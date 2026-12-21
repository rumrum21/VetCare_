
using System.Collections.Generic;
using VetCare.Models;

namespace VetCare.ViewModels
{
    public class OwnerDetailsViewModel
    {
        public Owner Owner { get; set; } = null!;

        public List<Pet> Pets { get; set; } = new List<Pet>();
    }
}
    