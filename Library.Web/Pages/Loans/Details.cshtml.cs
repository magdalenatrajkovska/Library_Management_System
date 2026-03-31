using Library.Domain.DTOs.Loan;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Loans
{
    public class DetailsModel : PageModel
    {
        private readonly ILoanService _loanService;

        public LoanResponseDto Loan { get; set; } = null!;

        public DetailsModel(ILoanService loanService)
        {
            _loanService = loanService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Loan = await _loanService.GetByIdAsync(id);
            if (Loan == null)
                return NotFound();

            return Page();
        }
    }
}
