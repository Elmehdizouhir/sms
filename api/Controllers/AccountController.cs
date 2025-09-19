using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using api.Dtos;
using api.Interfaces;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountController(ApplicationDbContext context, UserManager<AppUser> userManager
        , ITokenService tokenService
        , SignInManager<AppUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _tokenService = tokenService;
            _signInManager = signInManager;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            // Vérifier si email déjà utilisé
            if (_context.Comptes.Any(c => c.Email == dto.Email))
                return BadRequest("Email déjà utilisé");
            var appUser = new AppUser
            {
                UserName = dto.Cle, // Utilisation correcte de Cle
                Email = dto.Email // Utilisation correcte de Email
            };
            var createdUser = await _userManager.CreateAsync(appUser, dto.MotDePasse);

            if (!createdUser.Succeeded)
                return StatusCode(500, createdUser.Errors);

            var roleResult = await _userManager.AddToRoleAsync(appUser, dto.Role);

            if (!roleResult.Succeeded)
                return StatusCode(500, roleResult.Errors);
            // Création du compte
            var compte = new Compte
            {
                Email = dto.Email,
                Cle = dto.Cle,
                MotDePasseHash = dto.MotDePasse,
                Role = dto.Role
            };

            var employe = new Employe
            {
                Nom = dto.Nom,
                Prenom = dto.Prenom,
                LieuNaissance = dto.LieuNaissance,
                Nationalite = dto.Nationalite,
                SituationFamiliale = dto.SituationFamiliale,
                Adresse = dto.Adresse,
                Telephone = dto.Telephone,
                DateNaissance = dto.DateNaissance,
                CIN = dto.CIN,
                CNSS = dto.CNSS,
                Compte = compte
            };

            // Optionnel : ajouter un premier contrat
            if (!string.IsNullOrEmpty(dto.Fonction))
            {
                employe.Contrats = new List<Contrat>
                {
                    new Contrat
                    {
                        Fonction = dto.Fonction,
                    Salaire = dto.Salaire,
                    TypeContrat = dto.TypeContrat,
                    DateDebut = dto.DateDebut,
                    DateFin = dto.DateFin,
                    LieuTravail = dto.LieuTravail,
                    ModePaiement = dto.ModePaiement,
                    JourPaiement = dto.JourPaiement,
                    ClauseConfidentialite = dto.ClauseConfidentialite,
                    ClauseExclusivite = dto.ClauseExclusivite
                    }
                };
            }

            _context.Employes.Add(employe);
            await _context.SaveChangesAsync();

            return Ok(new NewUserDto
            {
                UserName = appUser.UserName, // Utilisation correcte de Email
                Email = appUser.Email, // Utilisation correcte de Email

                Token = await _tokenService.CreateToken(appUser)
            });
        }

        // login
        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == dto.Cle.ToLower());
            if (user == null)
            {
                return Unauthorized("Clé non valide!");
            }
            var results = await _signInManager.CheckPasswordSignInAsync(user, dto.MotDePasse, false);
            if (!results.Succeeded)
            {
                return Unauthorized("Mot de passe non valide!");
            }
            var role = await _userManager.GetRolesAsync(user);

            // Charger les données liées
            var employe = await _context.Employes
                .Include(e => e.Compte)
                .Include(e => e.Contrats)
                .Where(e => e.Compte.Email == user.Email)
                .Select(e => new UserDataDto
                {
                    EmployeId = e.Id,
                    Nom = e.Nom,
                    Prenom = e.Prenom,
                    Email = e.Compte.Email,
                    Cle = e.Compte.Cle,
                    Role = e.Compte.Role,
                    Telephone = e.Telephone,
                    Adresse = e.Adresse,
                    CIN = e.CIN,
                    CNSS = e.CNSS,
                    DateNaissance = e.DateNaissance,
                    Contrats = e.Contrats.Select(c => new ContratDto
                    {
                        Id = c.Id,
                        TypeContrat = c.TypeContrat,
                        Fonction = c.Fonction,
                        Categorie = c.Categorie,
                        Departement = c.Departement,
                        Salaire = c.Salaire,
                        DateDebut = c.DateDebut,
                        DateFin = c.DateFin,
                        LieuTravail = c.LieuTravail,
                        ModePaiement = c.ModePaiement,
                        JourPaiement = c.JourPaiement,
                        ClauseConfidentialite = c.ClauseConfidentialite,
                        ClauseExclusivite = c.ClauseExclusivite
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return Ok(new
            {
                UserName = user.UserName,
                Email = user.Email,
                Role = role.ToList(),
                Message = "Login successful",
                Token = await _tokenService.CreateToken(user),
                UserData = employe
            });
        }

    }
}