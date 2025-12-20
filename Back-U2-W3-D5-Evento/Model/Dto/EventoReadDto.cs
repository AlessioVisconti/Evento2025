namespace Back_U2_W3_D5_Evento.Model.Dto
{
    public class EventoReadDto
    {
        public Guid EventoId { get; set; }
        public string Titolo { get; set; }
        public DateTime Data { get; set; }
        public string Luogo { get; set; }

        public Guid ArtistaId { get; set; }
        public string ArtistaNome { get; set; }
    }
}
