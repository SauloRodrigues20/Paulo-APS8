using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventoApp.Models
{
    public class EventoViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(50, ErrorMessage = "Nome pode ter no máximo 50 caracteres")]
        [Display(Name = "Nome")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "Número de participantes é obrigatório")]
        [Range(1, int.MaxValue, ErrorMessage = "Número de participantes deve ser maior que zero")]
        [Display(Name = "Número de Participantes")]
        public int NumeroParticipantes { get; set; }

        [Required(ErrorMessage = "Data é obrigatória")]
        [DataType(DataType.Date)]
        [Display(Name = "Data do Evento")]
        public DateTime Data { get; set; }

        [Required(ErrorMessage = "Campo Ativo é obrigatório")]
        [Display(Name = "Ativo")]
        public bool Ativo { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Data.Date < DateTime.Today)
            {
                yield return new ValidationResult(
                    "Data não pode ser menor que a data atual",
                    new[] { nameof(Data) }
                );
            }
        }
    }
}
