using CreditCardEncryption.Data;
using CreditCardEncryption.Models;
using CreditCardEncryption.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CreditCardEncryption.Controllers
{
    public class PersonsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AesEncryptionService _encryptionService;

        public PersonsController(ApplicationDbContext context, AesEncryptionService encryptionService)
        {
            _context = context;
            _encryptionService = encryptionService;
        }

        // GET: /Persons
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var persons = await _context.Persons.ToListAsync();
            return View(persons);
        }

        // GET: /Persons/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new PersonCreateViewModel());
        }

        // POST: /Persons/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PersonCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var person = new Person
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                EncryptedCreditCardNumber = _encryptionService.Encrypt(model.CreditCardNumber),
                CreatedAt = DateTime.UtcNow
            };

            _context.Persons.Add(person);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Persoon {person.FirstName} {person.LastName} is opgeslagen met een versleuteld creditcardnummer.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Persons/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var person = await _context.Persons.FindAsync(id);
            if (person == null)
                return NotFound();

            string decryptedCard;
            try
            {
                decryptedCard = _encryptionService.Decrypt(person.EncryptedCreditCardNumber);
            }
            catch
            {
                decryptedCard = "[Kan niet ontsleutelen]";
            }

            ViewBag.DecryptedCreditCard = decryptedCard;
            return View(person);
        }

        // GET: /Persons/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var person = await _context.Persons.FindAsync(id);
            if (person == null)
                return NotFound();
            return View(person);
        }

        // POST: /Persons/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var person = await _context.Persons.FindAsync(id);
            if (person != null)
            {
                _context.Persons.Remove(person);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Persoon is verwijderd.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
