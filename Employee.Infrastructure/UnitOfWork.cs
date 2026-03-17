using Employee.Application.Interfaces;
using Employee.Infrastructure.Data;
using Employee.Domain.Entities;
using System.Threading.Tasks; 
using System;

namespace Employee.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly EmployeeDbContext _context;

        public IGenericRepository<Employee.Domain.Entities.Employee> Employees { get; private set; }
        public IGenericRepository<Department> Departments { get; private set; }
        public IGenericRepository<Designation> Designations { get; private set; }

        public UnitOfWork(EmployeeDbContext context)
        {
            _context = context;
            Employees = new GenericRepository<Employee.Domain.Entities.Employee>(_context);
            Departments = new GenericRepository<Department>(_context);
            Designations = new GenericRepository<Designation>(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}