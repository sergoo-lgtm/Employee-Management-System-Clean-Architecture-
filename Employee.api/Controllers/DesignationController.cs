using Employee.Application.Interfaces;
using Employee.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Employee.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public DesignationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var list = await _unitOfWork.Designations.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("FilterByDepartment/{departmentId}")]
        public ActionResult FilterByDepartment(int departmentId)
        {
            var list = _unitOfWork.Designations
                .Where(d => d.departmentid == departmentId)
                .ToList();

            return Ok(list);
        }

        [HttpPost("Add")]
        public async Task<ActionResult> Add([FromBody] Designation designation)
        {
            await _unitOfWork.Designations.AddAsync(designation);
            await _unitOfWork.CompleteAsync();
            return Ok("Designation added successfully");
        }

        [HttpPut("Update")]
        public async Task<ActionResult> Update([FromBody] Designation designation)
        {
            var existing = await _unitOfWork.Designations.GetByIdAsync(designation.designationid);
            if (existing == null) return NotFound("Designation not found");

            existing.designationName = designation.designationName;
            existing.departmentid = designation.departmentid;

            _unitOfWork.Designations.Update(existing);
            await _unitOfWork.CompleteAsync();
            return Ok("Designation updated successfully");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existing = await _unitOfWork.Designations.GetByIdAsync(id);
            if (existing == null) return NotFound("Designation not found");

            _unitOfWork.Designations.Delete(existing);
            await _unitOfWork.CompleteAsync();
            return Ok("Designation deleted successfully");
        }
    }
}