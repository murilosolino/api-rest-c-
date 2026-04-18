using System.ComponentModel.DataAnnotations;

namespace FilmesApi.Data;

public class CreateFilmeDto()
{
    [Required(ErrorMessage = "O campo titulo é obrigatório")]
    public string Titulo { get; set; }

    [Required(ErrorMessage = "O campo genero é obrigatório")]
    [StringLength(50, ErrorMessage = "O campo genero não pode ser maior que 50 caracteres")]
    public string Genero { get; set; }

    [Required(ErrorMessage = "O campo duracao é obrigatório")]
    [Range(70, 240, ErrorMessage = "O campo deve ser um valor entre 70 e 240")]
    public int Duracao { get; set; }
}