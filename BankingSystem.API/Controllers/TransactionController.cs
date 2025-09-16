using BankingSystem.Application.Services;
using BankingSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly TransactionService _service;

        public TransactionController(TransactionService service)
        {
            _service = service;
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessTransaction([FromBody] Transaction tx)
        {
            var result = await _service.ProcessTransactionAsync(tx, "api_user");
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransaction(Guid id)
        {
            var tx = await _service.GetTransactionAsync(id);
            if (tx == null) return NotFound();
            return Ok(tx);
        }
    }
}
