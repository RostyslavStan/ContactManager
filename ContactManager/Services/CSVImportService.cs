using ContactManager.Data;
using ContactManager.Models;
using CsvHelper.Configuration;
using CsvHelper;
using System.Globalization;
using ContactManager.ViewModels;
using ContactManager.Interfaces;
using ContactManager.DTOs;

namespace ContactManager.Services
{
    public class CsvImportService : ICsvImportService
    {
        private readonly IContactRepository _repository;
        private readonly ICsvMapper _mapper;

        public CsvImportService(IContactRepository repository, ICsvMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ImportResultDto> Import(Stream csvStream, CancellationToken ct = default)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                TrimOptions = TrimOptions.Trim,
                MissingFieldFound = null
            };

            using var reader = new StreamReader(csvStream);
            using var csv = new CsvReader(reader, config);

            var toInsert = new List<Contact>();
            var result = new ImportResultDto();
            var rowNumber = 2; 

            await foreach (var row in csv.GetRecordsAsync<CsvRow>(ct).WithCancellation(ct))
            {
                if (_mapper.TryMap(row, out var contact, out var error))
                {
                    toInsert.Add(contact);
                    result.Inserted++;
                }
                else
                {
                    result.Failed++;
                    result.Errors.Add(new ImportRowErrorDto { Row = rowNumber, Message = error });
                }
                rowNumber++;
            }

            await _repository.SaveContacts(toInsert, ct);

            return result;
        }
    }
}
