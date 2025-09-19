using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class UserDataDto
{
    public int EmployeId { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public string Email { get; set; }
    public string Cle { get; set; }
    public string Role { get; set; }
    public string Telephone { get; set; }
    public string Adresse { get; set; }
    public string CIN { get; set; }
    public string CNSS { get; set; }
    public DateTime? DateNaissance { get; set; }

    public List<ContratDto> Contrats { get; set; }
}

public class ContratDto
{
    public int Id { get; set; }
    public string TypeContrat { get; set; }
    public string Fonction { get; set; }
    public string Categorie { get; set; }
    public string Departement { get; set; }
    public decimal Salaire { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string LieuTravail { get; set; }
    public string ModePaiement { get; set; }
    public int JourPaiement { get; set; }
    public bool ClauseConfidentialite { get; set; }
    public bool ClauseExclusivite { get; set; }
}

}