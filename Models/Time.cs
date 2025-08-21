using System.ComponentModel.DataAnnotations;

namespace InterClasses.Models
{
    public class Time
    {
        public int TimeID { get; set; } // chave primária do (ID)

        [Required(ErrorMessage = "O nome do time é obrigatório.")]
        [MaxLength(50, ErrorMessage = "O nome do time pode ter no máximo 50 caracteres.")]
        [Display(Name = "Nome do Time")]
        public string? Nome { get; set; }

        // Relacionamento entre Models ( Tabela no Banco de Dados)
        // chave Estrageira
        [Display(Name = "Esporte")]

        public int EsporteID { get; set; } // Vincular o campo do ID da tabela
        public Esporte? Esporte { get; set; } // Vincular o objeto relacionado ao ID acima 
    }
}
