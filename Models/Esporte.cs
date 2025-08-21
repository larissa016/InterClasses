using System.ComponentModel.DataAnnotations;

namespace InterClasses.Models
{
    public class Esporte
    {
        public int EsporteID { get; set; }
        //torna o campo obrigatorio
        [Required(ErrorMessage = "o Nome do esporte  e obrigatorio")]
        [MaxLength(50, ErrorMessage = "o Nome do eseporte pode ter, no maximo, 50 caracteristicas")]
        [Display(Name = "Nome do Esporte")]
        public string? Nome { get; set; }
        [Required(ErrorMessage = "informe a quantidade maxima de jogadores por time ")]
        [Range(1, 25, ErrorMessage = " o numero de jogadores  deve estar 1 e 25.")]

        [Display(Name = "Quantidade de Jogadores")]
        public int? QtdJogadores { get; set; }
    }
}
