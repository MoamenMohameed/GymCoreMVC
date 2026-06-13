using GymCore.DbContexts;
using GymCore.Models;
using GymManagment.DAL.Repositorities.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Repositorities.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(Plan plan, CancellationToken ct = default)
        {
            _context.Add(plan);
            return await _context.SaveChanges(ct);
        }

        public Task<int> DeleteAsync(Plan plan, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(bool tracking = false, CancellationToken ct = default)
        {
             IQueryable<Plan> query = tracking ? _context.Plans : _context.Plans.AsNoTracking();
               return query;
        }

        public async Task<Plan> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync(id, ct);
        }

        public Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
