using Pr8Yungman.Models;
namespace Pr8Yungman.Service
{
    public class DbService
    {
        private Pr8YungContext _context;
        public Pr8YungContext Context => _context;

        private static DbService instance;
        public static DbService Instance
        {
            get
            {
                if (instance == null) instance = new DbService();
                return instance;
            }
        }
        private DbService()
        {
            _context = new Pr8YungContext();
        }
    }
}
