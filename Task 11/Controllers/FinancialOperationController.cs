using Microsoft.AspNetCore.Mvc;
using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.DTO;

namespace Task_11.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinancialOperationController : Controller
    {
        private readonly IFinancialOperationService _operationService;
        private readonly ITransactionsTypeService _transactionsTypeService;

        public FinancialOperationController(IFinancialOperationService operationService, ITransactionsTypeService transactionsTypeService)
        {
            _operationService = operationService;
            _transactionsTypeService = transactionsTypeService;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<FinancialOperationDTO>))]
        public async Task<IActionResult> GetAllFinancialOperations(CancellationToken token)
        {
            var financialOperations = await _operationService.GetAll(token);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(financialOperations);
        }

        [HttpGet("by-date/{date}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<FinancialOperationDTO>))]
        public async Task<IActionResult> GetAllFinancialOperationsByDate(CancellationToken token, DateTime date)
        {
            if (date == DateTime.MinValue)
            {
                return BadRequest("The date is incorrect");
            }

            var financialOperations = await _operationService.GetAllByDate(date ,token);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(financialOperations);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(200, Type = typeof(FinancialOperationDTO))]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetFinancialOperationById(CancellationToken token, int id)
        {
            var financialOperations = await _operationService.GetById(id, token);

            if(financialOperations == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(financialOperations);
        }

        [HttpPost]
        [ProducesResponseType (200)]
        [ProducesResponseType (400)]
        [ProducesResponseType (422)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateFinancialOperation([FromBody] FinancialOperationDTO operationDTO, CancellationToken token)
        {
            if (operationDTO == null )
            {
                return BadRequest("FinancialOperationDTO is null");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _transactionsTypeService.TransactionsTypeExist(operationDTO.TransactionsTypeId, token))
            {
                ModelState.AddModelError("", "This TransactionsTypeId does not exist");
                return StatusCode(422, ModelState);
            }

            if (!await _operationService.Create(operationDTO, token))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("Successfully created");
        }

        [HttpPut("{operationId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(422)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateFinancialOperation(int operationId, [FromBody] FinancialOperationDTO updatedOperation, CancellationToken token)
        {
            if (updatedOperation == null)
            {
                return BadRequest("FinancialOperationDTO is null");
            }

            if (operationId != updatedOperation.OperationId)
            {
                return BadRequest("Id and model Id do not match");
            }

            if (!await _operationService.FinancialOperationExist(operationId, token))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _transactionsTypeService.TransactionsTypeExist(updatedOperation.TransactionsTypeId, token))
            {
                ModelState.AddModelError("", "This TransactionsTypeId does not exist");
                return StatusCode(422, ModelState);
            }

            if (!await _operationService.Update(updatedOperation, token))
            {
                ModelState.AddModelError("", "Something went wrong while updating Financial Operation");
                return StatusCode(500, ModelState);
            }

            return Ok("Financial Operation updated successfully");
        }

        [HttpDelete("{operationId}")]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteFinancialOperation(int operationId, CancellationToken token)
        {
            if (! await _operationService.FinancialOperationExist(operationId, token))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _operationService.Delete(operationId, token))
            {
                ModelState.AddModelError("", "Something went wrong while deleting Financial Operation");
                return StatusCode(500, ModelState);
            }

            return Ok("Financial Operation deleted successfully");
        }
    }
}
