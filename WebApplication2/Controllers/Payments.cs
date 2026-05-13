using BookingBusinessLayer;
using BookingDataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly PaymentsBusiness _paymentsBusiness;

        public PaymentsController(PaymentsBusiness paymentsBusiness)
        {
            _paymentsBusiness = paymentsBusiness;
        }

        [HttpGet]
        public ActionResult<List<PaymentDTO>> GetAllPayments()
        {
            var payments = _paymentsBusiness.GetAllPayments();

            return Ok(payments);
        }

        [HttpGet("{id}")]
        public ActionResult<PaymentDTO> GetPaymentById(int id)
        {
            var payment = _paymentsBusiness.GetPaymentById(id);

            if (payment == null)
                return NotFound("Payment not found");

            return Ok(payment);
        }

        [HttpPost]
        public ActionResult AddPayment(PaymentDTO payment)
        {
            int result = _paymentsBusiness.AddPayment(payment);

            if (result <= 0)
                return BadRequest("Invalid payment data");

            return Ok(new
            {
                Message = "Payment added successfully",
                PaymentId = result
            });
        }

        [HttpPut]
        public ActionResult UpdatePayment(PaymentDTO payment)
        {
            int result = _paymentsBusiness.UpdatePayment(payment);

            if (result <= 0)
                return BadRequest("Update failed");

            return Ok("Payment updated successfully");
        }

        [HttpDelete("{id}")]
        public ActionResult DeletePayment(int id)
        {
            int result = _paymentsBusiness.DeletePayment(id);

            if (result <= 0)
                return BadRequest("Delete failed");

            return Ok("Payment deleted successfully");
        }

        [HttpPut("Confirm")]
        public ActionResult ConfirmPayment(PaymentDTO payment)
        {
            var result = _paymentsBusiness.ConfirmPayment(payment);

            if (result == null)
                return BadRequest("Payment confirmation failed");

            return Ok(result);
        }

        [HttpPut("Fail")]
        public ActionResult FailPayment(PaymentDTO payment)
        {
            var result = _paymentsBusiness.FailPayment(payment);

            if (result == null)
                return BadRequest("Payment fail operation failed");

            return Ok(result);
        }
    }
}
