using Employee.Application.Interfaces;
using Employee.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentMasterController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentMasterController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var list = await _unitOfWork.Departments.GetAllAsync();
            return Ok(list);
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add([FromBody] Department department)
        {
            await _unitOfWork.Departments.AddAsync(department);
            await _unitOfWork.CompleteAsync();
            return Ok("Department added successfully");
        }

      
        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var dept = await _unitOfWork.Departments.GetByIdAsync(id);
            if (dept == null) return NotFound();

            var hasEmployees = _unitOfWork.Designations
                .Where(d => d.departmentid == id)
                .Any(d => _unitOfWork.Employees.Where(e => e.designationtid == d.designationid).Any());

            if (hasEmployees)
                return BadRequest("لا يمكن حذف قسم عليه موظفين");

            _unitOfWork.Departments.Delete(dept);
            await _unitOfWork.CompleteAsync();
            return Ok("Deleted successfully");
        }
    }
}