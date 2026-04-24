using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Persistence.Repositories
{
    public class DentistRepository : Repository<Dentist>, IDentistRepository
    {
        private readonly CleanTeethDbContext context;
        public DentistRepository(CleanTeethDbContext context): base(context)
        {
            this.context = context; 
        }

        public async Task<IEnumerable<Dentist>> GetFiltered(string? name, string? email)
        {
            var queryable = context.Dentists.AsQueryable();

            try
            {
                if (!string.IsNullOrWhiteSpace(name))
                    queryable = queryable.Where(x => x.Name.Contains(name));

                if (!string.IsNullOrWhiteSpace(email))
                    queryable = queryable.Where(x => x.Email.Value.Contains(email));

                var result = await queryable.ToListAsync();
                return result;
            }
            catch
            {
                throw;
            }
           
        }
    }
}
