namespace Employee.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Employee.Domain.Entities.Employee> Employees { get; }
        IGenericRepository<Employee.Domain.Entities.Department> Departments { get; }
        IGenericRepository<Employee.Domain.Entities.Designation> Designations { get; }

        Task<int> CompleteAsync(); 
    }
}