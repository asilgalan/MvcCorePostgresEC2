using Microsoft.EntityFrameworkCore;
using MvcCorePostgresEC2.Data;
using MvcCorePostgresEC2.Models;
using System.Threading.Tasks;

namespace MvcCorePostgresEC2.Repositories
{
    public class DepartamentoRepository
    {

        private readonly HospitalContext context;

        public DepartamentoRepository(HospitalContext context)
        {

            this.context = context;


        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {

            return await this.context.Departamento.ToListAsync();
        }

        public async Task<Departamento> GetDepartamentoAsync(int id)
        {

            return  await this.context.Departamento.FirstOrDefaultAsync(x => x.Id == id);
        }

         public async Task createDepartamentoAsync(Departamento departamento)
        {
            await this.context.AddAsync(departamento);
            await this.context.SaveChangesAsync();
        }

    }
}
