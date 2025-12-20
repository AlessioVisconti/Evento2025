using Back_U2_W3_D5_Evento.Data;

namespace Back_U2_W3_D5_Evento.Services
{
    public abstract class BaseService
    {
        protected readonly EventoDbContext _context;

        protected BaseService(EventoDbContext context)
        {
            _context = context;
        }
        protected async Task<bool> SaveAsync()
        {
            bool result = false;

            try
            {
                result = await _context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return result;
        }
    }
}
