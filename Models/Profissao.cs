using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebPersonagens.Models 
{
    [Table("Profissoes")]
    public class Profissao
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(50)]
        [Display(Name = "Nome da Profissão")]
        public string Nome { get; set; }

        [Required]
        [StringLength(200)]
        public string Descricao { get; set; }

        public virtual ICollection<Personagem> Personagens { get; set; }
        public Profissao()
        {
            Nome = string.Empty;
            Descricao = string.Empty;
            Personagens = new List<Personagem>();
        }
        public Profissao(string Nome, string Descricao)
        {
            this.Nome = Nome;
            this.Descricao = Descricao;
            Personagens = new List<Personagem>();
        }
    }
}