using Microsoft.AspNetCore.Mvc;
using Task_11.BLL.Interfaces.IServices;
using Task_11.BLL.Models.DTO;

namespace Task_11.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsTypeController : Controller
    {
        private readonly ITransactionsTypeService _transactionsTypeService;
        public TransactionsTypeController(ITransactionsTypeService typeService)
        {
            _transactionsTypeService = typeService;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<TransactionsTypeDTO>))]
        public async Task<IActionResult> GetAllTransactionsTypes(CancellationToken token)
        {
            var transactionsTypes = await _transactionsTypeService.GetAll(token);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(transactionsTypes);
        }

        [HttpGet("by-income/{isIncome}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<TransactionsTypeDTO>))]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetTransactionTypeByIncome(CancellationToken token, bool isIncome)
        {
            var transactionsType = await _transactionsTypeService.GetAllByIncome(isIncome, token);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(transactionsType);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(200, Type = typeof(TransactionsTypeDTO))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetTransactionTypeById(CancellationToken token, int id)
        {
            var transactionsType = await _transactionsTypeService.GetById(id, token);

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (transactionsType == null)
            {
                return NotFound();
            }

            return Ok(transactionsType);
        }

        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateTransactionsType([FromBody] TransactionsTypeDTO typeDTO, CancellationToken token)
        {
            if (typeDTO == null)
            {
                return BadRequest("TransactionsTypeDTO is null");
            }

            if (await _transactionsTypeService.TransactionsTypeNameCheck(typeDTO.Name, token))
            {
                ModelState.AddModelError("", "Transactions Type already exists");
                return StatusCode(409, ModelState);
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _transactionsTypeService.Create(typeDTO, token))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("Successfully created");
        }

        [HttpPut("{typeId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> UpdateTransactionsType(int typeId, [FromBody] TransactionsTypeDTO updatedType, CancellationToken token)
        {
            if (updatedType == null)
            {
                return BadRequest("TransactionsTypeDTO is null");
            }

            if (typeId != updatedType.TypeId)
            {
                return BadRequest("Id and model id do not match");
            }

            if (!await _transactionsTypeService.TransactionsTypeExist(typeId, token))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _transactionsTypeService.Update(updatedType, token))
            {
                ModelState.AddModelError("", "Something went wrong while updating Transactions Type");
                return StatusCode(500, ModelState);
            }

            return Ok("Transactions Type updated successfully");
        }

        [HttpDelete("{typeId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteTransactionsType(CancellationToken token, int typeId) 
        {
            if (! await _transactionsTypeService.TransactionsTypeExist(typeId, token))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _transactionsTypeService.Delete(typeId, token))
            {
                ModelState.AddModelError("", "Something went wrong while deleting Transactions Type");
                return StatusCode(500, ModelState);
            }

            return Ok("Transactions Type deleted successfully");
        }
    }
}
