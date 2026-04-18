namespace FilmesApi.Data;

public class ReadFilmeDto
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Genero { get; set; }
    public int Duracao { get; set; }

    public DateTime HoraDaConsulta => DateTime.Now;
}