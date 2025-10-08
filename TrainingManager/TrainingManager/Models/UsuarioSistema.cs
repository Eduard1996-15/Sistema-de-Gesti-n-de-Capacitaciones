using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainingManager.Models
{
    public class UsuarioSistema : IdentityUser
    {
        //public int FuncionarioID { get; set; }
       
        public DateTime? FechaCreacion { get; set; }
        
        public string? Estado { get; set; }
        //public Funcionario Funcionario { get; set; }
    }
}