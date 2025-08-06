using FinalProjectMvc.Data;
using FinalProjectMvc.Helpers;
using FinalProjectMvc.Models;
using FinalProjectMvc.Services.Interfaces;
using FinalProjectMvc.ViewModels.UI.Basket;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Stripe.BillingPortal;
using Stripe.Checkout;
using Session = Stripe.Checkout.Session;
using SessionCreateOptions = Stripe.Checkout.SessionCreateOptions;
using SessionService = Stripe.Checkout.SessionService;

namespace FinalProjectMvc.Controllers
{
    public class PaymentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailSettings _emailSettings;
        private readonly IEmailService _emailService;
        private readonly IBasketService _basketService;
        public PaymentController(AppDbContext context, UserManager<AppUser> userManager, IOptions<EmailSettings> emailSettings, IEmailService emailService, IBasketService basketService)
        {
            _context = context;
            _userManager = userManager;
            _emailSettings = emailSettings.Value;
            _emailService = emailService;
            _basketService = basketService;
        }

        public async Task<IActionResult> Checkout()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CheckOut()
        {
            var basketDetails = await _basketService.GetBasketDatasAsync(); // burdan gəlməlidir

            if (basketDetails == null || !basketDetails.Any())
            {
                return RedirectToAction("Index", "Basket");
            }

            var domain = "https://localhost:7117/";

            var options = new SessionCreateOptions
            {
                SuccessUrl = domain + "payment/success",
                CancelUrl = domain + "payment/failed",
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
            };

            foreach (var item in basketDetails)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(item.Price * 100), // price * 100 cent
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Name
                        }
                    },
                    Quantity = item.Count
                });
            }

            var service = new SessionService();
            Session session = service.Create(options);

            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }


        public async Task<IActionResult> Success()
        {
            var basketCookie = Request.Cookies["basket"];

            if (string.IsNullOrEmpty(basketCookie))
            {
                return RedirectToAction("Index", "Home");
            }

            var basketItems = JsonConvert.DeserializeObject<List<BasketDetailVM>>(basketCookie);

            Response.Cookies.Delete("basket");

            try
            {
                await SendSuccessEmailAsync(basketItems);
            }
            catch (Exception ex)
            {
            }

            return RedirectToAction("Index", "Home", new { payment = "success" });
        }

        private async Task SendSuccessEmailAsync(List<BasketDetailVM> basketItems)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                Console.WriteLine("User tapılmadı - login olmayıb");
                return;
            }

            if (string.IsNullOrEmpty(user.Email))
            {
                Console.WriteLine("User email-i yoxdur");
                return;
            }

            Console.WriteLine($"Email göndəriləcək: {user.Email}");

            var subject = "Ödəniş uğurla tamamlandı";

            string body = $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Payment Confirmation</title>
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f8f3ef;
            margin: 0;
            padding: 0;
        }}
        .email-container {{
            max-width: 600px;
            margin: 30px auto;
            background-color: #fffdfb;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 6px 16px rgba(0, 0, 0, 0.1);
            border: 1px solid #e0d7ce;
        }}
        .email-header {{
            background-color: #6b4f3b;
            color: #fff8f0;
            text-align: center;
            padding: 20px 10px;
            border-radius: 8px 8px 0 0;
        }}
        .email-body {{
            padding: 20px;
            color: #3e2e20;
        }}
        .email-body h2 {{
            color: #4b382a;
        }}
        .product-details {{
            margin: 20px 0;
        }}
        .product-details table {{
            width: 100%;
            border-collapse: collapse;
            font-size: 14px;
        }}
        .product-details th, .product-details td {{
            border: 1px solid #ddd;
            padding: 10px;
            text-align: left;
        }}
        .product-details th {{
            background-color: #f0eae3;
        }}
        .email-footer {{
            background-color: #6b4f3b;
            color: white;
            text-align: center;
            padding: 12px;
            border-radius: 0 0 8px 8px;
            font-size: 13px;
        }}
    </style>
</head>
<body>
    <div class='email-container'>
        <div class='email-header'>
            <h1>Caffe Luna ☕</h1>
            <p>Your Cozy Coffee Companion</p>
        </div>
        <div class='email-body'>
            <h2>Hello {user.UserName},</h2>
            <p>We’re delighted to confirm that your payment was successful!</p>
            <p>Here’s a summary of the items you’ve ordered:</p>
            <div class='product-details'>
                <table>
                    <thead>
                        <tr>
                            <th>Product</th>
                            <th>Quantity</th>
                            <th>Total</th>
                        </tr>
                    </thead>
                    <tbody>";
            var basketDetails = await _basketService.GetBasketDatasAsync();
            foreach (var item in basketDetails)
            {
                body += $@"
                        <tr>
                            <td>{item.Name}</td>
                            <td>{item.Count}</td>
                            <td>${item.Total:F2}</td>
                        </tr>";
            }

            body += @"
                    </tbody>
                </table>
            </div>
            <p>Thank you for choosing Caffe Luna. We hope our coffee brightens your day!</p>
        </div>
        <div class='email-footer'>
            <p>&copy; 2025 Caffe Luna. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";

            _emailService.SendAsync(user.Email, subject, body);

        }
    }
}