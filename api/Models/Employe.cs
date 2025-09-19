using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class Employe
    {
        public int Id { get; set; }
        public int CompteId { get; set; }  // FK vers Compte
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string LieuNaissance { get; set; } = string.Empty;
        public string Nationalite { get; set; } = "Marocaine";
        public string SituationFamiliale { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public DateTime? DateNaissance { get; set; }
        public string CIN { get; set; } = string.Empty;
        public string CNSS { get; set; } = string.Empty;

        // Relation 1-1 avec Compte
        public Compte Compte { get; set; }

        // Relation 1-N avec Contrats
        public ICollection<Contrat> Contrats { get; set; }
    }
}