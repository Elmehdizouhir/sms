using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class RegisterDto
    {
        public string Email { get; set; } = string.Empty;
        public string Cle { get; set; } = string.Empty;
        public string MotDePasse { get; set; } = string.Empty;
        public string Role { get; set; } = "Employe";

        // Infos Employé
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

        // Optionnel : Contrat initial
        public string TypeContrat { get; set; } = "CDI"; // CDI, CDD, etc.
        public string Fonction { get; set; } = string.Empty;// Assistant de Directeur
        public string Categorie { get; set; } = string.Empty; // Employé, Cadre...
        public string Departement { get; set; } = string.Empty;
        public decimal Salaire { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
        public string LieuTravail { get; set; } = string.Empty;
        public string ModePaiement { get; set; } = "Virement"; // Virement, Chèque, Espèces
        public int JourPaiement { get; set; } = 5; // 5 du mois
        public bool ClauseConfidentialite { get; set; } = true;
        public bool ClauseExclusivite { get; set; } = true;
    }
}