using Library.Domain.DTOs.Loan;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _service;

        public LoansController(ILoanService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpPost("borrow")]
        public async Task<IActionResult> Borrow(BorrowBookDto dto)
        {
            await _service.BorrowBookAsync(dto);
            return Ok();
        }

        [HttpPost("return")]
        public async Task<IActionResult> Return(ReturnBookDto dto)
        {
            await _service.ReturnBookAsync(dto);
            return Ok();
        }
    }
}
