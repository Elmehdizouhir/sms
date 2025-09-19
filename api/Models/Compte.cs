using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace api.Models
{
    public class Compte
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        // La clé unique pour se connecter
        public string Cle { get; set; } = string.Empty;
        public string MotDePasseHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Employe"; // RH, Manager, Employe...

        // Relation 1-1 avec Employe
        public Employe Employe { get; set; }
        public string? UserId { get; set; }   // مفتاح خارجي ل AppUser
        [JsonIgnore]
        public AppUser? AppUser { get; set; }    // Navigation vers l'utilisateur
    }
}