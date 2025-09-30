using Microsoft.AspNetCore.Mvc;
using InvoicesAPI.Data;
using InvoicesAPI.Models;

namespace InvoicesAPI.web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceRepository _invoiceRepository;

        public InvoicesController(IInvoiceRepository invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInvoices()
        {
            try
            {
                var invoices = await _invoiceRepository.GetAllInvoicesAsync();
                return Ok(invoices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("buyer/{buyerRut}")]
        public async Task<IActionResult> GetInvoicesByBuyerRut(string buyerRut)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(buyerRut))
                {
                    return BadRequest("Buyer RUT is required");
                }

                var invoices = await _invoiceRepository.GetInvoicesByBuyerRutAsync(buyerRut);
                if (!invoices.Any())
                {
                    return NotFound($"No invoices found for buyer RUT: {buyerRut}");
                }

                return Ok(invoices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("top-buyer")]
        public async Task<IActionResult> GetTopBuyer()
        {
            try
            {
                var topBuyer = await _invoiceRepository.GetTopBuyerAsync();
                if (topBuyer == null)
                {
                    return NotFound("No buyers found");
                }

                return Ok(topBuyer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("buyers-summary")]
        public async Task<IActionResult> GetBuyersPurchasesSummary()
        {
            try
            {
                var summary = await _invoiceRepository.GetBuyersPurchasesSummaryAsync();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("grouped-by-comuna")]
        public async Task<IActionResult> GetInvoicesGroupedByComuna()
        {
            try
            {
                var grouped = await _invoiceRepository.GetInvoicesGroupedByComunaAsync();
                return Ok(grouped);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("comuna/{comuna}")]
        public async Task<IActionResult> GetInvoicesByComuna(double comuna)
        {
            try
            {
                var invoices = await _invoiceRepository.GetInvoicesByComunaAsync(comuna);
                if (!invoices.Any())
                {
                    return NotFound($"No invoices found for comuna: {comuna}");
                }

                return Ok(invoices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}