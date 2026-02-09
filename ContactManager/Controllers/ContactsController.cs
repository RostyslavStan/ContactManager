using ContactManager.Data;
using ContactManager.DTOs;
using ContactManager.Interfaces;
using ContactManager.Models;
using ContactManager.Services;
using ContactManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.IO;

namespace ContactManager.Controllers
{
    public class ContactsController : Controller
    {
        private readonly ICsvImportService _importService;
        private readonly IContactRepository _repository;

        public ContactsController(ICsvImportService importService, IContactRepository repository)
        {
            _importService = importService;
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var vm = new ContactsIndexVm
            {
                Contacts = await _repository.GetAllContacts(ct)
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadCsv(IFormFile file, CancellationToken ct)
        {
            ImportResultDto result;

            if (file == null || file.Length == 0)
            {
                result = new ImportResultDto();
                result.Errors.Add(new ImportRowErrorDto { Row = 0, Message = "File is empty" });
            }
            else
            {
                using var stream = file.OpenReadStream();
                result = await _importService.Import(stream, ct);
            }

            var vm = new ContactsIndexVm
            {
                Contacts = await _repository.GetAllContacts(ct),
                ImportResult = result
            };

            return View("Index", vm);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
        {
            var contact = (await _repository.GetAllContacts(ct)).FirstOrDefault(x => x.Id == id);
            if (contact == null) return NotFound();

            var dto = new ContactUpdateDto
            (
                contact.Name,
                contact.DateOfBirth,
                contact.Married,
                contact.Phone,
                contact.Salary
            );

            ViewBag.ContactId = id;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ContactUpdateDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ContactId = id;
                return View(dto);
            }

            var updated = new Contact
            {
                Id = id,
                Name = dto.Name.Trim(),
                Phone = dto.Phone.Trim(),
                Married = dto.Married,
                DateOfBirth = dto.DateOfBirth,
                Salary = dto.Salary
            };

            await _repository.UpdateContact(updated);
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await _repository.DeleteContact(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
