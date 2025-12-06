using System;
using System.ComponentModel.DataAnnotations;
using Enums;
namespace CrudSimples.Entities
{
    internal class Funcionario
    {
        [Required, Key]
        public int Id { get; set; }
        [Required, StringLength(70)]
        public string Nome { get; set; }
        [Required, StringLength(70), EmailAddress]
        public string Email { get; set; }
        [Required, Phone]
        public string Telefone { get; set; }
        [Required]
        public Sexo Sexo { get; set; }
        [Required]
        public string Setor { get; set; }
        [Required]
        public TipoDeContrato TipoDeContrato { get; set; }
        [Required]
        public DateTime DataDeCadastro { get; set; }
        public DateTime? DataDeAtualizacao { get; set; }
    }
}
