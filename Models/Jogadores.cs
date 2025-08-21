using System.ComponentModel.DataAnnotations;

namespace InterClasses.Models
{
    public class Jogadores
    {
        public int JogadoresID { get; set; } // chave primária do (ID)
        [Required(ErrorMessage = "o campo Nome do jogador e obrigatorio ")]
        [MaxLength(50, ErrorMessage = "O nome do jogador pode ter no máximo 50 caracteres.")]
        [Display(Name = "Nome do Jogador")]
        public string? Nome { get; set; }
        [required(ErrorMessage = "o campo Numero do jogador e obrigatorio  ")]
        [Range(1, 999, ErrorMessage = "O numero do jogador deve estar entre 1 e 999.")]
        [Display(Name = "Numero")]
        public int? Numero { get; set; }
        [Display(Name = "posição")]
        public string? Posição { get; set; }

        // Relacionamento jogadores x time
        [Display(Name = "Time")]
        public int TimeID { get; set; }
        public Time? Time { get; set; }
    }
}
