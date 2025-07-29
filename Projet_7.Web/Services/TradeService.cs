using AutoMapper;
using Projet_7.Core.Domain;
using Projet_7.Core.DTO;
using Projet_7.Core.Interfaces;
using Projet_7.Core.Utilities;

namespace Projet_7.Web.Services
{
    public class TradeService
    {
        private readonly ITradeRepository _tradeRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<TradeService> _logger;

        public TradeService(ITradeRepository tradeRepository, IMapper mapper, ILogger<TradeService> logger)
        {
            _tradeRepository = tradeRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Result<IEnumerable<TradeDto>>> GetAllAsync()
        {
            _logger.LogInformation("Attempting to retrieve all Trades");
            var entities = await _tradeRepository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<TradeDto>>(entities);
            _logger.LogInformation("Successfully retrieved {TradeCount} Trades", dtos.Count());
            return Result<IEnumerable<TradeDto>>.Success(dtos);
        }

        public async Task<Result<TradeDto>> GetByIdAsync(int id)
        {
            _logger.LogInformation("Attempting to retrieve Trade with ID {TradeId}", id);
            var entity = await _tradeRepository.GetByIdAsync(id);
            if (entity == null)
            {
                _logger.LogWarning("Trade with ID {TradeId} not found", id);
                return Result<TradeDto>.Failure($"The Trade with ID {id} does not exist.");
            }
            _logger.LogInformation("Successfully retrieved Trade with ID {TradeId}", id);
            return Result<TradeDto>.Success(_mapper.Map<TradeDto>(entity));
        }

        public async Task<Result<TradeDto>> CreateAsync(TradeDto dto)
        {
            _logger.LogInformation("Attempting to create new Trade with Account: {Account}", dto.Account);
            var entity = _mapper.Map<Trade>(dto);
            var created = await _tradeRepository.CreateAsync(entity);
            if (created == null || created.Id <= 0)
            {
                _logger.LogWarning("Failed to create Trade - repository returned null or invalid ID");
                return Result<TradeDto>.Failure("Failed to create Trade.");
            }
            var createdDto = _mapper.Map<TradeDto>(created);
            _logger.LogInformation("Successfully created Trade with ID {TradeId}", created.Id);
            return Result<TradeDto>.Success(createdDto);
        }

        public async Task<Result<TradeDto>> UpdateAsync(int id, TradeDto dto)
        {
            _logger.LogInformation("Attempting to update Trade with ID {TradeId}", id);
            var existing = await _tradeRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Cannot update - Trade with ID {TradeId} not found", id);
                return Result<TradeDto>.Failure($"The Trade with ID {id} does not exist.");
            }
            _logger.LogDebug("Found existing Trade {TradeId}, updating fields", id);
            _mapper.Map(dto, existing);
            await _tradeRepository.UpdateAsync(existing);
            var updatedDto = _mapper.Map<TradeDto>(existing);
            _logger.LogInformation("Successfully updated Trade with ID {TradeId}", id);
            return Result<TradeDto>.Success(updatedDto);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            _logger.LogInformation("Attempting to delete Trade with ID {TradeId}", id);
            var existing = await _tradeRepository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Cannot delete - Trade with ID {TradeId} not found", id);
                return Result<bool>.Failure($"The Trade with ID {id} does not exist.");
            }
            var deleted = await _tradeRepository.DeleteAsync(existing);
            if (deleted)
            {
                _logger.LogInformation("Successfully deleted Trade with ID {TradeId}", id);
                return Result<bool>.Success(true);
            }
            else
            {
                _logger.LogWarning("Failed to delete Trade with ID {TradeId} - repository returned false", id);
                return Result<bool>.Failure("Failed to delete Trade.");
            }
        }
    }
}
