using Microsoft.AspNetCore.Mvc;
using ServerAPI.Models;
using ServerAPI.Repositories;

namespace ServerAPI.Controllers
{
    [ApiController]
    [Route("api/markets")]
    public class MarketController(IMarketRepository marketRepository,
        ILogger<MarketController> logger) : ControllerBase
    {
        private readonly IMarketRepository _marketRepository = marketRepository; // market repository
        private readonly ILogger<MarketController> _logger = logger; // market controller logger

        // get all markets
        [HttpGet]
        public async Task<ActionResult<List<MarketModel>>> GetAll()
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "GET All Markets action\n\t" +
                "START: ({Date} | {StartTime})",
                DateOnly.FromDateTime(DateTime.Today),
                startTime.TimeOfDay);

            // get all markets
            List<MarketModel> markets = await _marketRepository.GetAllAsync();

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on error
            if (markets == null) 
            {
                _logger.LogError(
                    "GET All Markets impossible without data source ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(DateTime.Today),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "GET All Markets returned {RowCount} rows ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                markets.Count,
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(DateTime.Today),
                endTime.TimeOfDay);

            return Ok(markets);
        }

        // get market by ID
        [HttpGet("{marketID}")]
        public async Task<ActionResult<MarketModel>> GetById(string marketID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "GET Market by ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // get market by ID
            MarketModel? market = await _marketRepository.GetByIdAsync(marketID);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging if market was not found
            if (market == null)
            {
                _logger.LogWarning(
                    "GET Market by ID returned 0 rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "GET Market by ID returned 1 row ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return Ok(market);
        }

        // create new market
        [HttpPost]
        public async Task<ActionResult<MarketModel>> Post(MarketModel market)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "POST Market action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // create new market
            MarketModel createdMarket = await _marketRepository.CreateAsync(market);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging on success
            _logger.LogInformation(
                "POST Market 1 row inserted ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return CreatedAtAction(nameof(GetById), new { marketID = createdMarket.ID }, createdMarket);
        }

        // update existing market by ID
        [HttpPut("{marketID}")]
        public async Task<ActionResult<MarketModel>> Put(string marketID, MarketModel market)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "PUT Market by ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // update market by ID
            MarketModel? updatedMarket = await _marketRepository.UpdateAsync(marketID, market);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging if market was not found
            if (updatedMarket == null)
            {
                _logger.LogWarning(
                    "PUT Market by ID returned 0 rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "PUT Market by ID 1 row updated ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return Ok(updatedMarket);
        }

        // delete market by ID
        [HttpDelete("{marketID}")]
        public async Task<IActionResult> Delete(string marketID)
        {
            // start logging
            DateTime startTime = DateTime.Now;
            _logger.LogInformation(
                "DELETE Market by ID action\n\t" +
                "START: ({StartDate} | {StartTime})",
                DateOnly.FromDateTime(startTime),
                startTime.TimeOfDay);

            // delete market by ID
            bool isDeleted = await _marketRepository.DeleteAsync(marketID);

            // end logging
            DateTime endTime = DateTime.Now;
            TimeSpan timeDiff = endTime - startTime;

            // end logging if market was not found
            if (!isDeleted)
            {
                _logger.LogWarning(
                    "DELETE Market by ID returned 0 rows ({ElapsedMilliseconds}ms)\n\t" +
                    "END: ({EndDate} | {EndTime})\n",
                    timeDiff.TotalMilliseconds,
                    DateOnly.FromDateTime(endTime),
                    endTime.TimeOfDay);

                return NotFound();
            }

            // end logging on success
            _logger.LogInformation(
                "DELETE Market by ID 1 row deleted ({ElapsedMilliseconds}ms)\n\t" +
                "END: ({EndDate} | {EndTime})\n",
                timeDiff.TotalMilliseconds,
                DateOnly.FromDateTime(endTime),
                endTime.TimeOfDay);

            return NoContent();
        }
    }
}
