using EQMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EQMS.Repository.Implementation.QMS
{
    public class ComplaintRepository : Repository<CUSTOMER_COMPLAINT>
    {
        private readonly EQMSDbContext _context;
        public ComplaintRepository(EQMSDbContext _context) : base(_context)
        {
            this._context = _context;
        }

    }
}
