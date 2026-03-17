using Employee.Application.Interfaces;
using Employee.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var list = await _unitOfWork.Employees.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("FilterSortPage")]
        public async Task<ActionResult> FilterSortPage(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortBy = "employeeid",
            [FromQuery] bool sortDesc = false,
            [FromQuery] string? search = null)
        {
            var query = _unitOfWork.Employees.Where(e => true); 

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(e =>
                    e.name.ToLower().Contains(search) ||
                    e.email.ToLower().Contains(search) ||
                    e.contactNum.ToLower().Contains(search));
            }

            // الترتيب
            var sortField = sortBy?.ToLower();
            if (sortField == "name")
                query = sortDesc ? query.OrderByDescending(e => e.name) : query.OrderBy(e => e.name);
            else if (sortField == "email")
                query = sortDesc ? query.OrderByDescending(e => e.email) : query.OrderBy(e => e.email);
            else
                query = sortDesc ? query.OrderByDescending(e => e.employeeid) : query.OrderBy(e => e.employeeid);

            var totalRecords = query.Count();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            var data = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            return Ok(new { page, pageSize, totalPages, totalRecords, data });
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add([FromBody] Employee.Domain.Entities.Employee employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // التحقق من التكرار باستخدام الـ Repository
            var exists = _unitOfWork.Employees.Where(e => e.contactNum == employee.contactNum).Any();
            if (exists) return Conflict("Contact number already exists.");

            await _unitOfWork.Employees.AddAsync(employee);
            await _unitOfWork.CompleteAsync();
            return Ok("Employee added successfully");
        }

        [HttpPut("Update")]
        public async Task<ActionResult> Update([FromBody] Employee.Domain.Entities.Employee employee)
        {
            var existing = await _unitOfWork.Employees.GetByIdAsync(employee.employeeid);
            if (existing == null) return NotFound("Employee not found");

            existing.name = employee.name;
            existing.contactNum = employee.contactNum;
            existing.email = employee.email;
            existing.city = employee.city;
            existing.state = employee.state;
            existing.pincode = employee.pincode;
            existing.designationtid = employee.designationtid;

            _unitOfWork.Employees.Update(existing);
            await _unitOfWork.CompleteAsync();
            return Ok("Employee updated successfully");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existing = await _unitOfWork.Employees.GetByIdAsync(id);
            if (existing == null) return NotFound("Employee not found");

            _unitOfWork.Employees.Delete(existing);
            await _unitOfWork.CompleteAsync();
            return Ok("Employee deleted successfully");
        }
    }
}