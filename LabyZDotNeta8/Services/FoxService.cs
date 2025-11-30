using LabyZDotNeta8.Data;
using LabyZDotNeta8.Models;
using LabyZDotNeta8.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace LabyZDotNeta8.Services
{
    public class FoxService
    {
        private readonly IFoxesRepository _foxesRepository;
        private readonly ILogger<FoxService> _logger;

        public FoxService(IFoxesRepository foxesRepository, ILogger<FoxService> logger)
        {
            _foxesRepository = foxesRepository;
            _logger = logger;
        }

        public IActionResult GetAll()
        {
            try
            {
                var foxes = _foxesRepository.GetAll()
                    .OrderByDescending(x => x.Loves)
                    .ThenBy(x => x.Hates)
                    .ToList();

                return new OkObjectResult(foxes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania listy lisów");
                throw new FoxServiceException("Błąd podczas pobierania listy lisów", ex);
            }
        }

        public IActionResult Get(int id)
        {
            try
            {
                var fox = _foxesRepository.Get(id);

                if (fox == null)
                {
                    _logger.LogWarning("Lis o ID {Id} nie został znaleziony", id);
                    return new NotFoundResult();
                }

                return new OkObjectResult(fox);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania lisa o ID {Id}", id);
                throw new FoxServiceException($"Błąd podczas pobierania lisa o ID {id}", ex);
            }
        }

        public IActionResult Add(Fox fox)
        {
            try
            {
                _foxesRepository.Add(fox);
                _logger.LogInformation("Dodano nowego lisa o ID {Id}", fox.Id);

                return new CreatedAtActionResult(
                    actionName: "Get",
                    controllerName: null,
                    routeValues: new { id = fox.Id },
                    value: fox);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas dodawania nowego lisa");
                throw new FoxServiceException("Błąd podczas dodawania nowego lisa", ex);
            }
        }

        public IActionResult Love(int id)
        {
            try
            {
                var fox = _foxesRepository.Get(id);

                if (fox == null)
                {
                    _logger.LogWarning("Nie można polubić - lis o ID {Id} nie istnieje", id);
                    return new NotFoundResult();
                }

                fox.Loves++;
                _foxesRepository.Update(id, fox);
                _logger.LogInformation("Lis o ID {Id} został polubiony. Aktualna liczba: {Loves}", id, fox.Loves);

                return new OkObjectResult(fox);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas polubienia lisa o ID {Id}", id);
                throw new FoxServiceException($"Błąd podczas polubienia lisa o ID {id}", ex);
            }
        }

        public IActionResult Hate(int id)
        {
            try
            {
                var fox = _foxesRepository.Get(id);

                if (fox == null)
                {
                    _logger.LogWarning("Nie można znienawidzić - lis o ID {Id} nie istnieje", id);
                    return new NotFoundResult();
                }

                fox.Hates++;
                _foxesRepository.Update(id, fox);
                _logger.LogInformation("Lis o ID {Id} został znienawidzony. Aktualna liczba: {Hates}", id, fox.Hates);

                return new OkObjectResult(fox);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas znienawidzenia lisa o ID {Id}", id);
                throw new FoxServiceException($"Błąd podczas znienawidzenia lisa o ID {id}", ex);
            }
        }
    }
}