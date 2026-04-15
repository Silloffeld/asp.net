using CreditCardEncryption.Models;
using CreditCardEncryption.Services;
using Microsoft.AspNetCore.Mvc;

namespace CreditCardEncryption.Controllers
{
    public class EncryptController : Controller
    {
        private readonly AesEncryptionService _encryptionService;

        public EncryptController(AesEncryptionService encryptionService)
        {
            _encryptionService = encryptionService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new EncryptViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(EncryptViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.EncryptedResult = _encryptionService.Encrypt(model.CreditCardNumber!);
            return View(model);
        }
    }
}
