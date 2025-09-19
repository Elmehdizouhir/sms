using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class Contrat
    {
        public int Id { get; set; }
        public int EmployeId { get; set; }  // FK vers Employe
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
        // Relation N-1 avec Employe
        public Employe Employe { get; set; }
    }
}