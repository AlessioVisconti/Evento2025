namespace Back_U2_W3_D5_Evento.Model.Dto
{
    public class BigliettoReadDto
    {
        public Guid BigliettoId { get; set; }
        public Guid EventoId { get; set; }
        public string EventoTitolo { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }

        public bool IsReserved { get; set; }
        public DateTime ReservedAt { get; set; }
    }
}
